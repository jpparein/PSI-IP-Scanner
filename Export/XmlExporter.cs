using System.Text;
using System.Xml;
using PSI_IP_Scanner.Models;

namespace PSI_IP_Scanner.Export
{
    public class XmlExporter
    {
        public void Export(string filePath, List<HostInfo> hosts)
        {
            var settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "  ",
                Encoding = Encoding.UTF8
            };

            using var writer = XmlWriter.Create(filePath, settings);
            writer.WriteStartDocument();
            writer.WriteStartElement("PSIIPScanner");

            writer.WriteStartElement("ScanInfo");
            writer.WriteElementString("Date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            writer.WriteElementString("TotalHosts", hosts.Count.ToString());
            writer.WriteElementString("AliveHosts", hosts.Count(h => h.IsAlive).ToString());
            writer.WriteElementString("DeadHosts", hosts.Count(h => !h.IsAlive).ToString());
            writer.WriteEndElement();

            writer.WriteStartElement("Hosts");

            foreach (var host in hosts.OrderBy(h => h.IpAddress))
            {
                writer.WriteStartElement("Host");

                writer.WriteElementString("IPAddress", host.IpAddress);
                writer.WriteElementString("IsAlive", host.IsAlive.ToString());
                writer.WriteElementString("PingTime", host.PingTime.ToString());
                writer.WriteElementString("Hostname", host.Hostname);
                writer.WriteElementString("MACAddress", host.MacAddress);
                writer.WriteElementString("Vendor", host.MacVendor);
                writer.WriteElementString("Status", host.Status);

                if (host.OpenPorts.Count > 0)
                {
                    writer.WriteStartElement("OpenPorts");
                    foreach (var port in host.OpenPorts)
                    {
                        writer.WriteElementString("Port", port.ToString());
                    }
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.WriteEndDocument();
        }
    }
}
