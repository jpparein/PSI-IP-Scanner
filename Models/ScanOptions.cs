namespace PSI_IP_Scanner.Models
{
    public class ScanOptions
    {
        public string StartIp { get; set; } = string.Empty;
        public string EndIp { get; set; } = string.Empty;
        public int[] Ports { get; set; } = { 80, 443, 21, 22, 23, 25, 53, 110, 139, 445, 3389, 8080 };
        public int Timeout { get; set; } = 1000;
        public int MaxThreads { get; set; } = 200;
        public int ThreadDelay { get; set; } = 5;
        public int PingCount { get; set; } = 1;
        public int PortTimeout { get; set; } = 1500;
        public bool AdaptPortTimeout { get; set; } = true;
        public int MinPortTimeout { get; set; } = 100;
        public bool ResolveHostname { get; set; } = true;
        public bool ResolveMac { get; set; } = true;
        public bool ScanPorts { get; set; } = true;
        public bool ScanDeadHosts { get; set; } = false;
        public int DnsTimeout { get; set; } = 1000;
    }
}
