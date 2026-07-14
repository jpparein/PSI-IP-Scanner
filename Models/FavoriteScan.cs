namespace PSI_IP_Scanner.Models
{
    public class FavoriteScan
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
        public DateTime Created { get; set; } = DateTime.Now;
    }
}
