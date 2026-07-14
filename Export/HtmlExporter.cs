using System.Text;
using PSI_IP_Scanner.Models;
using PSI_IP_Scanner.Services;

namespace PSI_IP_Scanner.Export
{
    public class HtmlExporter
    {
        public void Export(string filePath, List<HostInfo> hosts, DateTime scanDate, TimeSpan duration)
        {
            var aliveHosts = hosts.Where(h => h.IsAlive).ToList();
            var deadHosts = hosts.Where(h => !h.IsAlive).ToList();
            var hostsWithPorts = aliveHosts.Where(h => h.OpenPorts.Count > 0).ToList();
            var pingTimes = aliveHosts.Where(h => h.PingTime > 0).Select(h => h.PingTime).ToList();

            var avgPing = pingTimes.Count > 0 ? pingTimes.Average() : 0;
            var minPing = pingTimes.Count > 0 ? pingTimes.Min() : 0;
            var maxPing = pingTimes.Count > 0 ? pingTimes.Max() : 0;
            var totalPorts = aliveHosts.Sum(h => h.OpenPorts.Count);

            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='en'>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='UTF-8'>");
            sb.AppendLine("<meta name='viewport' content='width=device-width, initial-scale=1.0'>");
            sb.AppendLine("<title>PSI IP Scanner - Scan Report</title>");
            sb.AppendLine("<style>");
            sb.AppendLine(@"
* { margin: 0; padding: 0; box-sizing: border-box; }
body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background: #f5f7fa; color: #333; padding: 20px; }
.container { max-width: 1200px; margin: 0 auto; }
.header { background: linear-gradient(135deg, #1a5276, #2e86c1); color: white; padding: 30px; border-radius: 12px; margin-bottom: 20px; }
.header h1 { font-size: 28px; margin-bottom: 5px; }
.header p { opacity: 0.9; font-size: 14px; }
.stats-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 15px; margin-bottom: 20px; }
.stat-card { background: white; padding: 20px; border-radius: 10px; box-shadow: 0 2px 8px rgba(0,0,0,0.08); text-align: center; }
.stat-card .value { font-size: 32px; font-weight: bold; color: #2e86c1; }
.stat-card .label { font-size: 13px; color: #666; margin-top: 5px; }
.stat-card.alive .value { color: #27ae60; }
.stat-card.dead .value { color: #e74c3c; }
.stat-card.ports .value { color: #f39c12; }
.chart-bar { background: #ecf0f1; border-radius: 20px; height: 24px; margin: 10px 0; overflow: hidden; }
.chart-bar .fill { height: 100%; border-radius: 20px; transition: width 0.3s; }
.chart-bar .fill.alive { background: linear-gradient(90deg, #27ae60, #2ecc71); }
.chart-bar .fill.dead { background: linear-gradient(90deg, #e74c3c, #c0392b); }
.section { background: white; border-radius: 10px; padding: 20px; margin-bottom: 20px; box-shadow: 0 2px 8px rgba(0,0,0,0.08); }
.section h2 { font-size: 18px; margin-bottom: 15px; color: #2c3e50; border-bottom: 2px solid #eee; padding-bottom: 10px; }
table { width: 100%; border-collapse: collapse; font-size: 13px; }
th { background: #f8f9fa; padding: 12px 10px; text-align: left; font-weight: 600; color: #555; border-bottom: 2px solid #dee2e6; position: sticky; top: 0; }
td { padding: 10px; border-bottom: 1px solid #eee; }
tr:hover { background: #f8f9fa; }
.status-dot { display: inline-block; width: 10px; height: 10px; border-radius: 50%; margin-right: 8px; }
.status-dot.alive { background: #27ae60; }
.status-dot.dead { background: #e74c3c; }
.ping-bar { display: inline-block; height: 6px; border-radius: 3px; background: #3498db; min-width: 2px; }
.port-tag { display: inline-block; background: #eaf2f8; color: #2e86c1; padding: 2px 8px; border-radius: 4px; margin: 2px; font-size: 12px; }
.port-tag.filtered { background: #fdf2e9; color: #e67e22; }
.footer { text-align: center; color: #999; font-size: 12px; margin-top: 30px; padding: 20px; }
");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<div class='container'>");

            // Header
            sb.AppendLine("<div class='header'>");
            sb.AppendLine($"<h1>PSI IP Scanner - Scan Report</h1>");
            sb.AppendLine($"<p>Generated: {scanDate:yyyy-MM-dd HH:mm:ss} | Duration: {duration.TotalSeconds:F1}s | Range: {hosts.FirstOrDefault()?.IpAddress} - {hosts.LastOrDefault()?.IpAddress}</p>");
            sb.AppendLine("</div>");

            // Stats cards
            sb.AppendLine("<div class='stats-grid'>");
            sb.AppendLine($"<div class='stat-card'><div class='value'>{hosts.Count}</div><div class='label'>Total Hosts</div></div>");
            sb.AppendLine($"<div class='stat-card alive'><div class='value'>{aliveHosts.Count}</div><div class='label'>Alive Hosts</div></div>");
            sb.AppendLine($"<div class='stat-card dead'><div class='value'>{deadHosts.Count}</div><div class='label'>Dead Hosts</div></div>");
            sb.AppendLine($"<div class='stat-card ports'><div class='value'>{totalPorts}</div><div class='label'>Open Ports Found</div></div>");
            sb.AppendLine($"<div class='stat-card'><div class='value'>{avgPing:F0}ms</div><div class='label'>Avg Ping Time</div></div>");
            sb.AppendLine("</div>");

            // Alive/Dead ratio bar
            if (hosts.Count > 0)
            {
                var alivePercent = (double)aliveHosts.Count / hosts.Count * 100;
                var deadPercent = 100 - alivePercent;
                sb.AppendLine("<div class='section'>");
                sb.AppendLine("<h2>Host Status Distribution</h2>");
                sb.AppendLine("<div class='chart-bar'>");
                sb.AppendLine($"<div class='fill alive' style='width:{alivePercent:F1}%'></div>");
                sb.AppendLine("</div>");
                sb.AppendLine($"<p style='font-size:13px;color:#666;'>Alive: {alivePercent:F1}% ({aliveHosts.Count}) | Dead: {deadPercent:F1}% ({deadHosts.Count})</p>");
                sb.AppendLine("</div>");
            }

            // Alive hosts table
            if (aliveHosts.Count > 0)
            {
                sb.AppendLine("<div class='section'>");
                sb.AppendLine($"<h2>Alive Hosts ({aliveHosts.Count})</h2>");
                sb.AppendLine("<div style='overflow-x:auto;'>");
                sb.AppendLine("<table>");
                sb.AppendLine("<tr><th>Status</th><th>IP Address</th><th>Ping</th><th>Hostname</th><th>MAC Address</th><th>Vendor</th><th>Open Ports</th></tr>");

                foreach (var h in aliveHosts.OrderBy(h => IpToUInt32(h.IpAddress)))
                {
                    var pingWidth = Math.Min(100, h.PingTime / 10.0);
                    sb.AppendLine("<tr>");
                    sb.AppendLine($"<td><span class='status-dot alive'></span>Alive</td>");
                    sb.AppendLine($"<td><strong>{h.IpAddress}</strong></td>");
                    sb.AppendLine($"<td>{h.PingTime}ms <span class='ping-bar' style='width:{pingWidth}px'></span></td>");
                    sb.AppendLine($"<td>{h.Hostname}</td>");
                    sb.AppendLine($"<td>{h.MacAddress}</td>");
                    sb.AppendLine($"<td>{h.MacVendor}</td>");
                    sb.AppendLine("<td>");
                    foreach (var p in h.OpenPorts.OrderBy(p => p))
                    {
                        var svc = ServiceDetection.GetServiceName(p);
                        var label = string.IsNullOrEmpty(svc) ? p.ToString() : $"{p}({svc})";
                        sb.AppendLine($"<span class='port-tag'>{label}</span>");
                    }
                    sb.AppendLine("</td>");
                    sb.AppendLine("</tr>");
                }

                sb.AppendLine("</table>");
                sb.AppendLine("</div>");
                sb.AppendLine("</div>");
            }

            // Dead hosts
            if (deadHosts.Count > 0)
            {
                sb.AppendLine("<div class='section'>");
                sb.AppendLine($"<h2>Dead Hosts ({deadHosts.Count})</h2>");
                sb.AppendLine("<div style='overflow-x:auto;'>");
                sb.AppendLine("<table>");
                sb.AppendLine("<tr><th>Status</th><th>IP Address</th></tr>");

                foreach (var h in deadHosts.OrderBy(h => IpToUInt32(h.IpAddress)))
                {
                    sb.AppendLine("<tr>");
                    sb.AppendLine($"<td><span class='status-dot dead'></span>Dead</td>");
                    sb.AppendLine($"<td>{h.IpAddress}</td>");
                    sb.AppendLine("</tr>");
                }

                sb.AppendLine("</table>");
                sb.AppendLine("</div>");
                sb.AppendLine("</div>");
            }

            // Footer
            sb.AppendLine("<div class='footer'>");
            sb.AppendLine("Generated by PSI IP Scanner | <a href='https://github.com/anomalyco/opencode'>GitHub</a>");
            sb.AppendLine("</div>");

            sb.AppendLine("</div>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private static uint IpToUInt32(string ip)
        {
            if (System.Net.IPAddress.TryParse(ip, out var address))
                return BitConverter.ToUInt32(address.GetAddressBytes(), 0);
            return 0;
        }
    }
}
