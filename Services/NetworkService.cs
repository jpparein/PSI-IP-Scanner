using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace PSI_IP_Scanner.Services
{
    public class NetworkInfo
    {
        public string NetworkName { get; set; } = string.Empty;
        public string CidrNotation { get; set; } = string.Empty;
        public string Gateway { get; set; } = string.Empty;
        public string StartIp { get; set; } = string.Empty;
        public string EndIp { get; set; } = string.Empty;
        public int TotalHosts { get; set; }
    }

    public class NetworkService
    {
        private static readonly string[] IgnoredPrefixes = [
            "vpn", "tun", "tap", "vmnet", "vethernet", "docker",
            "vbox", "virtualbox", "hyper-v", "hyper", "wsl",
            "cisco", "juniper", "hamachi", "zerotier", "tailscale",
            "openvpn", "wireguard", "pptp", "l2tp", "ikev",
            "pseudo", "miniport", "wan", "isatap", "teredo"
        ];

        public NetworkInfo? DetectLocalNetwork()
        {
            try
            {
                var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(n => n.OperationalStatus == OperationalStatus.Up &&
                                n.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                                n.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
                                n.NetworkInterfaceType != NetworkInterfaceType.Unknown)
                    .ToList();

                // Prefer interface with a default gateway
                IPInterfaceProperties? bestProps = null;
                UnicastIPAddressInformation? bestAddr = null;
                string? bestGateway = null;

                foreach (var iface in interfaces)
                {
                    var props = iface.GetIPProperties();
                    var addr = props.UnicastAddresses
                        .FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork);

                    if (addr == null) continue;

                    var gw = props.GatewayAddresses
                        .FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork &&
                                            !g.Address.Equals(IPAddress.Any));

                    // Skip virtual/VPN adapters
                    var name = iface.Description.ToLowerInvariant();
                    if (IgnoredPrefixes.Any(p => name.Contains(p)))
                        continue;

                    if (gw != null)
                    {
                        // This adapter has a gateway - best candidate
                        bestProps = props;
                        bestAddr = addr;
                        bestGateway = gw.Address.ToString();
                        break;
                    }

                    // Remember first adapter without gateway as fallback
                    if (bestProps == null)
                    {
                        bestProps = props;
                        bestAddr = addr;
                        bestGateway = null;
                    }
                }

                // If no preferred adapter found, try all remaining (including virtual)
                if (bestAddr == null)
                {
                    foreach (var iface in interfaces)
                    {
                        var props = iface.GetIPProperties();
                        var addr = props.UnicastAddresses
                            .FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork);

                        if (addr != null)
                        {
                            bestProps = props;
                            bestAddr = addr;
                            bestGateway = props.GatewayAddresses
                                .FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork &&
                                                    !g.Address.Equals(IPAddress.Any))?.Address.ToString();
                            break;
                        }
                    }
                }

                if (bestAddr == null) return null;

                var localIp = bestAddr.Address;
                var mask = bestAddr.IPv4Mask;

                // If mask is all zeros, try to get it from the gateway subnet
                if (mask == null || mask.Equals(IPAddress.Any))
                {
                    if (bestGateway != null && IPAddress.TryParse(bestGateway, out var gwAddr))
                    {
                        var gwBytes = gwAddr.GetAddressBytes();
                        var ipBytes = localIp.GetAddressBytes();

                        // Heuristic: same /24, /16, or /8
                        if (gwBytes[0] == ipBytes[0] && gwBytes[1] == ipBytes[1] && gwBytes[2] == ipBytes[2])
                            mask = IPAddress.Parse("255.255.255.0");
                        else if (gwBytes[0] == ipBytes[0] && gwBytes[1] == ipBytes[1])
                            mask = IPAddress.Parse("255.255.0.0");
                        else if (gwBytes[0] == ipBytes[0])
                            mask = IPAddress.Parse("255.0.0.0");
                        else
                            mask = IPAddress.Parse("255.255.255.0");
                    }
                    else
                    {
                        mask = IPAddress.Parse("255.255.255.0"); // Assume /24
                    }
                }

                var ipBytesFinal = localIp.GetAddressBytes();
                var maskBytes = mask.GetAddressBytes();

                var networkBytes = new byte[4];
                var broadcastBytes = new byte[4];
                for (int i = 0; i < 4; i++)
                {
                    networkBytes[i] = (byte)(ipBytesFinal[i] & maskBytes[i]);
                    broadcastBytes[i] = (byte)(ipBytesFinal[i] | ~maskBytes[i]);
                }

                uint network = BitConverter.ToUInt32(networkBytes, 0);
                uint broadcast = BitConverter.ToUInt32(broadcastBytes, 0);

                int prefix = MaskToPrefix(maskBytes);

                string gateway = bestGateway ?? "N/A";

                int totalHosts = (int)(broadcast - network - 1);
                if (totalHosts < 0) totalHosts = 0;

                return new NetworkInfo
                {
                    NetworkName = $"Local Network",
                    CidrNotation = $"{networkBytes[0]}.{networkBytes[1]}.{networkBytes[2]}.{networkBytes[3]}/{prefix}",
                    Gateway = gateway,
                    StartIp = prefix >= 31
                        ? $"{networkBytes[0]}.{networkBytes[1]}.{networkBytes[2]}.{networkBytes[3]}"
                        : $"{networkBytes[0]}.{networkBytes[1]}.{networkBytes[2]}.{networkBytes[3] + 1}",
                    EndIp = prefix >= 31
                        ? $"{broadcastBytes[0]}.{broadcastBytes[1]}.{broadcastBytes[2]}.{broadcastBytes[3]}"
                        : $"{broadcastBytes[0]}.{broadcastBytes[1]}.{broadcastBytes[2]}.{broadcastBytes[3] - 1}",
                    TotalHosts = totalHosts
                };
            }
            catch
            {
                return null;
            }
        }

        private static int MaskToPrefix(byte[] mask)
        {
            uint maskUint = BitConverter.ToUInt32(mask, 0);
            int prefix = 0;
            uint bit = 0x80000000;
            while ((maskUint & bit) != 0)
            {
                prefix++;
                bit >>= 1;
            }
            return prefix;
        }
    }
}
