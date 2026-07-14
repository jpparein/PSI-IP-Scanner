namespace PSI_IP_Scanner.Services
{
    public class AppPreferences
    {
        public int MaxThreads { get; set; } = 200;
        public int ThreadDelay { get; set; } = 5;
        public int PingTimeout { get; set; } = 1000;
        public int PingCount { get; set; } = 3;
        public bool ResolveHostname { get; set; } = true;
        public int DnsTimeout { get; set; } = 1000;
        public bool ResolveMac { get; set; } = true;
        public bool ScanPorts { get; set; } = true;
        public bool ScanDeadHosts { get; set; } = false;
        public string PortSelection { get; set; } = "21, 22, 23, 25, 53, 80, 110, 139, 443, 445, 3389, 8080";
        public int PortTimeout { get; set; } = 1500;
        public bool AdaptPortTimeout { get; set; } = true;
        public int MinPortTimeout { get; set; } = 100;
        public DisplayFilter DisplayFilter { get; set; } = DisplayFilter.AllHosts;
        public bool ShowGridLines { get; set; } = true;
        public bool FullRowSelect { get; set; } = true;
        public bool AskScanConfirmation { get; set; } = true;
        public string Language { get; set; } = "en-US";
    }
}
