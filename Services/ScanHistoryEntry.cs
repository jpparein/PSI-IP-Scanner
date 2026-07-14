using PSI_IP_Scanner.Models;

namespace PSI_IP_Scanner.Services
{
    public class ScanHistoryEntry
    {
        public string StartIp { get; set; } = string.Empty;
        public string EndIp { get; set; } = string.Empty;
        public string Ports { get; set; } = string.Empty;
        public int AliveHosts { get; set; }
        public int TotalHosts { get; set; }
        public DateTime ScanDate { get; set; }
        public string Duration { get; set; } = string.Empty;
        public List<HostInfo> Results { get; set; } = new();
    }
}
