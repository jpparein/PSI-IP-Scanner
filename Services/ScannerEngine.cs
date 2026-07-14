using System.Collections.Concurrent;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using PSI_IP_Scanner.Models;

namespace PSI_IP_Scanner.Services
{
    public class ScannerEngine
    {
        private CancellationTokenSource? _cts;
        private bool _isScanning;

        public bool IsScanning => _isScanning;

        public event Action? ScanCompleted;
        public event Action<string>? ErrorOccurred;

        private readonly ConcurrentQueue<HostInfo> _resultsQueue = new();
        private readonly ConcurrentDictionary<string, string> _arpCache = new();
        private int _scannedCount;
        private int _aliveCount;
        private int _deadCount;
        private int _totalCount;

        public bool TryDequeue(out HostInfo? host)
        {
            host = null;
            return _resultsQueue.TryDequeue(out host);
        }

        public async Task StartScanAsync(ScanOptions options)
        {
            if (_isScanning) return;

            _cts = new CancellationTokenSource();
            _isScanning = true;
            _scannedCount = 0;
            _aliveCount = 0;
            _deadCount = 0;

            try
            {
                var ips = GenerateIpRange(options.StartIp, options.EndIp);
                _totalCount = ips.Count;

                if (options.ResolveMac)
                    await RefreshArpCache().ConfigureAwait(false);

                var semaphore = new SemaphoreSlim(options.MaxThreads);
                var tasks = new List<Task>();

                foreach (var ip in ips)
                {
                    if (_cts.Token.IsCancellationRequested) break;

                    await semaphore.WaitAsync(_cts.Token);

                    var currentIp = ip;
                    var task = Task.Run(async () =>
                    {
                        try
                        {
                            var host = await ScanHost(currentIp, options, _cts.Token);

                            Interlocked.Increment(ref _scannedCount);
                            if (host.IsAlive)
                                Interlocked.Increment(ref _aliveCount);
                            else
                                Interlocked.Increment(ref _deadCount);

                            _resultsQueue.Enqueue(host);
                        }
                        finally
                        {
                            semaphore.Release();
                        }
                    }, _cts.Token);

                    tasks.Add(task);
                }

                await Task.WhenAll(tasks);
                ScanCompleted?.Invoke();
            }
            catch (OperationCanceledException)
            {
                ScanCompleted?.Invoke();
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke($"Scan error: {ex.Message}");
            }
            finally
            {
                _isScanning = false;
                _cts?.Dispose();
                _cts = null;
            }
        }

        public ScanProgress GetCurrentProgress()
        {
            return new ScanProgress
            {
                TotalHosts = _totalCount,
                ScannedHosts = _scannedCount,
                AliveHosts = _aliveCount,
                DeadHosts = _deadCount
            };
        }

        public void StopScan()
        {
            _cts?.Cancel();
        }

        private async Task<HostInfo> ScanHost(string ip, ScanOptions options, CancellationToken ct)
        {
            var host = new HostInfo { IpAddress = ip };

            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(ip, options.Timeout).ConfigureAwait(false);
                if (reply.Status == IPStatus.Success)
                {
                    host.IsAlive = true;
                    host.PingTime = reply.RoundtripTime;
                }
            }
            catch
            {
                host.IsAlive = false;
            }

            if (!host.IsAlive && !options.ScanDeadHosts)
                return host;

            if (host.IsAlive && options.ResolveHostname)
            {
                try
                {
                    var entry = await Dns.GetHostEntryAsync(ip).ConfigureAwait(false);
                    host.Hostname = entry.HostName;
                }
                catch { }
            }

            if (host.IsAlive && options.ResolveMac)
            {
                try
                {
                    var mac = await GetMacAddressAsync(ip).ConfigureAwait(false);
                    if (mac != null)
                    {
                        host.MacAddress = mac;
                        host.MacVendor = GetVendor(mac);
                    }
                }
                catch { }
            }

            if (host.IsAlive && options.ScanPorts && options.Ports.Length > 0)
            {
                foreach (var port in options.Ports)
                {
                    if (ct.IsCancellationRequested) break;

                    try
                    {
                        using var client = new TcpClient();
                        var connectTask = client.ConnectAsync(ip, port);
                        var delayTask = Task.Delay(options.PortTimeout, ct);

                        if (await Task.WhenAny(connectTask, delayTask).ConfigureAwait(false) == connectTask)
                        {
                            if (connectTask.IsCompletedSuccessfully && client.Connected)
                                host.OpenPorts.Add(port);
                        }
                    }
                    catch { }
                }
            }

            return host;
        }

        private async Task<string?> GetMacAddressAsync(string ip)
        {
            if (_arpCache.TryGetValue(ip, out var cached))
                return cached;

            var mac = await QueryArpForIp(ip).ConfigureAwait(false);
            if (mac != null)
                _arpCache[ip] = mac;
            return mac;
        }

        private async Task RefreshArpCache()
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo("arp", "-a")
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using var process = System.Diagnostics.Process.Start(psi);
                if (process != null)
                {
                    var output = await process.StandardOutput.ReadToEndAsync().ConfigureAwait(false);
                    await process.WaitForExitAsync().ConfigureAwait(false);

                    foreach (var line in output.Split('\n'))
                    {
                        var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length < 2) continue;

                        for (int i = 0; i < parts.Length; i++)
                        {
                            if (parts[i].Length == 17 && parts[i].Count(c => c == '-') == 5)
                            {
                                var mac = parts[i].Replace('-', ':').ToUpper();
                                if (i > 0 && IPAddress.TryParse(parts[i - 1], out _))
                                    _arpCache.TryAdd(parts[i - 1], mac);
                                else if (i + 1 < parts.Length && IPAddress.TryParse(parts[i + 1], out _))
                                    _arpCache.TryAdd(parts[i + 1], mac);
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private async Task<string?> QueryArpForIp(string ip)
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo("arp", $"-a {ip}")
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using var process = System.Diagnostics.Process.Start(psi);
                if (process != null)
                {
                    var output = await process.StandardOutput.ReadToEndAsync().ConfigureAwait(false);
                    await process.WaitForExitAsync().ConfigureAwait(false);

                    foreach (var line in output.Split('\n'))
                    {
                        if (!line.Contains(ip)) continue;
                        var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var part in parts)
                        {
                            if (part.Length == 17 && part.Count(c => c == '-') == 5)
                                return part.Replace('-', ':').ToUpper();
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        private static string GetVendor(string mac) => OuiDatabase.Lookup(mac);

        private static uint IpToUInt32(byte[] bytes)
        {
            return ((uint)bytes[0] << 24) | ((uint)bytes[1] << 16) | ((uint)bytes[2] << 8) | bytes[3];
        }

        private static byte[] UInt32ToBytes(uint value)
        {
            return new byte[] { (byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value };
        }

        private static List<string> GenerateIpRange(string startIp, string endIp)
        {
            var ips = new List<string>();

            if (!IPAddress.TryParse(startIp, out var start) || !IPAddress.TryParse(endIp, out var end))
                return ips;

            uint startNum = IpToUInt32(start.GetAddressBytes());
            uint endNum = IpToUInt32(end.GetAddressBytes());

            if (endNum < startNum)
                (startNum, endNum) = (endNum, startNum);

            long count = (long)endNum - startNum + 1;
            if (count > 65536) count = 65536;

            for (long i = startNum; i < startNum + count; i++)
            {
                var bytes = UInt32ToBytes((uint)i);
                ips.Add($"{bytes[0]}.{bytes[1]}.{bytes[2]}.{bytes[3]}");
            }

            return ips;
        }
    }
}
