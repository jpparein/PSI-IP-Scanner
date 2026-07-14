namespace PSI_IP_Scanner.Models
{
    public class ScanStats
    {
        public int TotalScanned { get; set; }
        public int AliveHosts { get; set; }
        public int DeadHosts { get; set; }
        public int HostsWithOpenPorts { get; set; }
        public int TotalOpenPorts { get; set; }
        public double AvgPingTime { get; set; }
        public long MinPingTime { get; set; }
        public long MaxPingTime { get; set; }
        public TimeSpan Duration { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
