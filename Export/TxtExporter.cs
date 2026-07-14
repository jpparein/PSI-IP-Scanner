using System.Text;
using PSI_IP_Scanner.Models;

namespace PSI_IP_Scanner.Export
{
    public class TxtExporter
    {
        public void Export(string filePath, List<HostInfo> hosts)
        {
            var sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("  PSI IP Scanner - Scan Results");
            sb.AppendLine($"  Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"  Total hosts: {hosts.Count}");
            sb.AppendLine($"  Alive: {hosts.Count(h => h.IsAlive)}");
            sb.AppendLine($"  Dead: {hosts.Count(h => !h.IsAlive)}");
            sb.AppendLine("========================================");
            sb.AppendLine();

            foreach (var host in hosts.Where(h => h.IsAlive).OrderBy(h => h.IpAddress))
            {
                sb.AppendLine($"IP:        {host.IpAddress}");
                sb.AppendLine($"Hostname:  {host.Hostname}");
                sb.AppendLine($"Ping:      {host.PingTime} ms");
                sb.AppendLine($"MAC:       {host.MacAddress}");
                sb.AppendLine($"Vendor:    {host.MacVendor}");
                if (host.OpenPorts.Count > 0)
                {
                    sb.AppendLine($"Ports:     {host.OpenPortsString}");
                }
                sb.AppendLine("----------------------------------------");
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}
