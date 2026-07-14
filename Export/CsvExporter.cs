using System.Text;
using PSI_IP_Scanner.Models;

namespace PSI_IP_Scanner.Export
{
    public class CsvExporter
    {
        public void Export(string filePath, List<HostInfo> hosts)
        {
            var sb = new StringBuilder();
            sb.AppendLine("IP Address,Ping (ms),Hostname,MAC Address,Vendor,Status,Open Ports");

            foreach (var host in hosts.OrderBy(h => h.IpAddress))
            {
                sb.AppendLine($"{Escape(host.IpAddress)},{host.PingTime},{Escape(host.Hostname)},{Escape(host.MacAddress)},{Escape(host.MacVendor)},{host.Status},{Escape(host.OpenPortsString)}");
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private static string Escape(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }
    }
}
