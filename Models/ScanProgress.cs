namespace PSI_IP_Scanner.Models
{
    public class ScanProgress
    {
        public int TotalHosts { get; set; }
        public int ScannedHosts { get; set; }
        public int AliveHosts { get; set; }
        public int DeadHosts { get; set; }
        public int PercentComplete => TotalHosts > 0
            ? (int)((double)ScannedHosts / TotalHosts * 100)
            : 0;
    }
}
