using System.Text.Json;
using PSI_IP_Scanner.Models;

namespace PSI_IP_Scanner.Export
{
    public class JsonExporter
    {
        public void Export(string filePath, List<HostInfo> hosts)
        {
            var data = new
            {
                scanDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalHosts = hosts.Count,
                aliveHosts = hosts.Count(h => h.IsAlive),
                deadHosts = hosts.Count(h => !h.IsAlive),
                hosts = hosts.Select(h => new
                {
                    ip = h.IpAddress,
                    alive = h.IsAlive,
                    pingTime = h.PingTime,
                    hostname = h.Hostname,
                    macAddress = h.MacAddress,
                    macVendor = h.MacVendor,
                    openPorts = h.OpenPorts.OrderBy(p => p).ToArray(),
                    filteredPorts = h.FilteredPorts.OrderBy(p => p).ToArray()
                }).ToArray()
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, json);
        }
    }
}
