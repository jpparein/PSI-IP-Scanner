namespace PSI_IP_Scanner.Models
{
    public class ScanProfile
    {
        public string Name { get; set; } = "";
        public string StartIp { get; set; } = "";
        public string EndIp { get; set; } = "";
        public string Ports { get; set; } = "";
        public bool ResolveHostname { get; set; } = true;
        public bool ResolveMac { get; set; } = true;
        public bool ScanPorts { get; set; } = true;
        public int Threads { get; set; } = 100;
        public int Timeout { get; set; } = 1000;
        public int ThreadDelay { get; set; } = 20;
        public int PingCount { get; set; } = 3;
        public int PortTimeout { get; set; } = 1500;
        public bool AdaptPortTimeout { get; set; } = true;
        public int MinPortTimeout { get; set; } = 100;
        public bool ScanDeadHosts { get; set; } = false;
        public int DnsTimeout { get; set; } = 1000;
        public string DisplayFilter { get; set; } = "AllHosts";
        public DateTime Created { get; set; } = DateTime.Now;
    }
}
