namespace PSI_IP_Scanner.Services
{
    public static class ServiceDetection
    {
        private static readonly Dictionary<int, string> KnownServices = new()
        {
            { 20, "FTP Data" },
            { 21, "FTP" },
            { 22, "SSH" },
            { 23, "Telnet" },
            { 25, "SMTP" },
            { 53, "DNS" },
            { 80, "HTTP" },
            { 110, "POP3" },
            { 111, "RPCBind" },
            { 135, "RPC" },
            { 137, "NetBIOS" },
            { 138, "NetBIOS" },
            { 139, "NetBIOS" },
            { 143, "IMAP" },
            { 443, "HTTPS" },
            { 445, "SMB" },
            { 993, "IMAPS" },
            { 995, "POP3S" },
            { 1433, "MSSQL" },
            { 1521, "Oracle" },
            { 3306, "MySQL" },
            { 3389, "RDP" },
            { 5432, "PostgreSQL" },
            { 5900, "VNC" },
            { 6379, "Redis" },
            { 8080, "HTTP-Proxy" },
            { 8443, "HTTPS-Alt" },
            { 27017, "MongoDB" }
        };

        private static readonly Dictionary<string, int[]> Presets = new()
        {
            { "Common Web", new[] { 80, 443, 8080, 8443 } },
            { "Remote Desktop", new[] { 3389, 5900, 5901 } },
            { "Database", new[] { 3306, 5432, 1433, 1521, 27017, 6379 } },
            { "Email", new[] { 25, 110, 143, 465, 587, 993, 995 } },
            { "File Sharing", new[] { 20, 21, 445, 139 } },
            { "SSH/Telnet", new[] { 22, 23 } },
            { "DNS/DHCP", new[] { 53, 67, 68 } },
            { "Windows", new[] { 135, 139, 445, 3389 } },
            { "Linux", new[] { 22, 80, 443 } }
        };

        public static string GetServiceName(int port)
        {
            return KnownServices.TryGetValue(port, out var name) ? name : string.Empty;
        }

        public static string FormatPortsWithServices(List<int> ports)
        {
            if (ports == null || ports.Count == 0) return string.Empty;

            var sorted = new List<int>(ports);
            sorted.Sort();

            var parts = new List<string>();
            foreach (var p in sorted)
            {
                var svc = GetServiceName(p);
                parts.Add(string.IsNullOrEmpty(svc) ? p.ToString() : $"{p}({svc})");
            }

            return string.Join(", ", parts);
        }

        public static Dictionary<string, int[]> GetPresets() => Presets;
    }
}
