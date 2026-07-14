using PSI_IP_Scanner.Services;

namespace PSI_IP_Scanner.Models
{
    public class HostInfo
    {
        public string IpAddress { get; set; } = string.Empty;
        public bool IsAlive { get; set; }
        public long PingTime { get; set; }
        public string Hostname { get; set; } = string.Empty;
        public string MacAddress { get; set; } = string.Empty;
        public string MacVendor { get; set; } = string.Empty;
        public List<int> OpenPorts { get; set; } = new();
        public List<int> FilteredPorts { get; set; } = new();

        public string OpenPortsString => ServiceDetection.FormatPortsWithServices(OpenPorts);

        public string FilteredPortsString
        {
            get
            {
                if (FilteredPorts.Count == 0) return string.Empty;
                var sorted = new List<int>(FilteredPorts);
                sorted.Sort();
                return string.Join(", ", sorted);
            }
        }

        public string Status => IsAlive ? "Alive" : "Dead";
    }
}
