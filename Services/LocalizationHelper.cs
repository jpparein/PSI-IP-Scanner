using System.Globalization;
using System.Text.Json;

namespace PSI_IP_Scanner.Services
{
    public static class LocalizationHelper
    {
        private static Dictionary<string, string> _strings = new();
        private static string _currentCulture = "en-US";

        public static void Load(string cultureCode)
        {
            _currentCulture = cultureCode;
            _strings = LoadStrings(cultureCode);
        }

        public static string Get(string key, params object[] args)
        {
            if (_strings.TryGetValue(key, out var value))
            {
                if (args.Length > 0)
                {
                    try { value = string.Format(value, args); }
                    catch { }
                }
                return value;
            }

            // Fallback to English
            if (_currentCulture != "en-US")
            {
                var enStrings = LoadStrings("en-US");
                if (enStrings.TryGetValue(key, out var enValue))
                {
                    if (args.Length > 0)
                    {
                        try { enValue = string.Format(enValue, args); }
                        catch { }
                    }
                    return enValue;
                }
            }

            return key;
        }

        private static Dictionary<string, string> LoadStrings(string cultureCode)
        {
            try
            {
                var assembly = System.Reflection.Assembly.GetExecutingAssembly();
                var resourceName = $"PSI_IP_Scanner.Resources.lang.{cultureCode}.json";

                using var stream = assembly.GetManifestResourceStream(resourceName);
                if (stream == null) return GetDefaultEnglish();

                using var reader = new StreamReader(stream);
                var json = reader.ReadToEnd();
                var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                return dict ?? GetDefaultEnglish();
            }
            catch
            {
                return GetDefaultEnglish();
            }
        }

        private static Dictionary<string, string> GetDefaultEnglish()
        {
            return new Dictionary<string, string>
            {
                // Form
                ["FormTitle"] = "PSI IP Scanner",

                // Menus
                ["Menu.File"] = "&File",
                ["Menu.SelectPorts"] = "Select &Ports...",
                ["Menu.Profiles"] = "&Profiles...",
                ["Menu.ExportCsv"] = "Export to CS&V...",
                ["Menu.ExportTxt"] = "Export to &TXT...",
                ["Menu.ExportXml"] = "Export to XM&L...",
                ["Menu.ExportJson"] = "Export to JS&ON...",
                ["Menu.ExportHtml"] = "Export to &HTML Report...",
                ["Menu.ExportSelection"] = "Export &Selection...",
                ["Menu.Exit"] = "E&xit",
                ["Menu.Scan"] = "&Scan",
                ["Menu.StartScan"] = "&Start Scan",
                ["Menu.StopScan"] = "&Stop Scan",
                ["Menu.RescanSelected"] = "&Rescan Selected IPs",
                ["Menu.DeleteSelected"] = "&Delete Selected IPs",
                ["Menu.CopyIp"] = "&Copy Selected IP(s)",
                ["Menu.CopyIpPorts"] = "Copy IP:Por&ts",
                ["Menu.WakeOnLan"] = "Wake-on-LAN (Send Magic Packet)",
                ["Menu.History"] = "Recent Scans...",
                ["Menu.Tools"] = "&Tools",
                ["Menu.Preferences"] = "&Preferences...",
                ["Menu.Fetchers"] = "Select &Fetchers...",
                ["Menu.SelectAlive"] = "Select &Alive Hosts",
                ["Menu.SelectDead"] = "Select &Dead Hosts",
                ["Menu.SelectWithPorts"] = "Select Hosts with &Open Ports",
                ["Menu.SelectWithoutPorts"] = "Select Hosts &without Open Ports",
                ["Menu.SelectInvert"] = "&Invert Selection",
                ["Menu.ScanStats"] = "Scan S&tatistics...",
                ["Menu.SubnetCalc"] = "&Subnet Calculator...",
                ["Menu.Language"] = "&Language",
                ["Menu.English"] = "English",
                ["Menu.French"] = "Français",
                ["Menu.German"] = "Deutsch",
                ["Menu.Spanish"] = "Español",
                ["Menu.Italian"] = "Italiano",
                ["Menu.Portuguese"] = "Português",
                ["Menu.Dutch"] = "Nederlands",
                ["Menu.Russian"] = "Русский",
                ["Menu.Chinese"] = "中文",
                ["Menu.Japanese"] = "日本語",
                ["Menu.Help"] = "&Help",
                ["Menu.About"] = "&About PSI IP Scanner",
                ["Menu.Website"] = "&Website",
                ["Menu.FAQ"] = "&FAQ",
                ["Menu.ReportIssue"] = "&Report an Issue",

                // Labels
                ["Label.IPRange"] = "IP Range:",
                ["Label.To"] = "to",
                ["Label.CIDR"] = "CIDR (opt.):",
                ["Label.Ports"] = "Ports:",
                ["Label.Threads"] = "Threads:",
                ["Label.Timeout"] = "Timeout:",
                ["Label.Search"] = "  Search:",

                // Checkboxes
                ["Checkbox.ResolveHostnames"] = "Resolve Hostnames",
                ["Checkbox.ResolveMAC"] = "Resolve MAC",
                ["Checkbox.ScanPorts"] = "Scan Ports",

                // Columns
                ["Column.IPAddress"] = "IP Address",
                ["Column.Ping"] = "Ping",
                ["Column.Hostname"] = "Hostname",
                ["Column.MACAddress"] = "MAC Address",
                ["Column.Vendor"] = "Vendor",
                ["Column.OpenPorts"] = "Open Ports",

                // Context Menu
                ["Context.CopyIP"] = "Copy IP Address",
                ["Context.CopyAll"] = "Copy All Host Info",
                ["Context.Rescan"] = "Rescan IP(s)",
                ["Context.Delete"] = "Delete IP(s)",
                ["Context.OpenHTTP"] = "Open in Browser (HTTP)",
                ["Context.Telnet"] = "Open Telnet",

                // Placeholders
                ["Placeholder.CIDR"] = "e.g. 192.168.1.0/24",
                ["Placeholder.Search"] = "Filter by IP, hostname, MAC, port...",

                // Buttons
                ["Button.Detect"] = "⟳ Detect",
                ["Button.Scan"] = "▶ Scan",
                ["Button.Stop"] = "■ Stop",

                // Status
                ["Status.Ready"] = "Ready",
                ["Status.Alive"] = " ● Alive: {0} ",
                ["Status.Dead"] = " ● Dead: {0} ",
                ["Status.Total"] = " Total: {0}/{1} ",
                ["Status.Time"] = " Time: {0}s ",
                ["Status.LoadedProfile"] = "Loaded {0} - {1}",

                // Ports
                ["Ports.WindowTitle"] = "Port Details",
                ["Ports.lblTitle"] = "Open Ports for {0}",
                ["Ports.btnClose"] = "Close",
                ["Ports.ColPort"] = "Port",
                ["Ports.ColState"] = "State",
                ["Ports.ColService"] = "Service",
                ["Ports.StateOpen"] = "Open",
                ["Ports.StateUnknown"] = "Unknown",

                // Stats
                ["Stats.WindowTitle"] = "Scan Statistics",
                ["Stats.NA"] = "N/A",
                ["Stats.btnClose"] = "Close",
                ["Stats.lblTotalScanned"] = "Total Scanned:",
                ["Stats.lblAliveHosts"] = "Alive Hosts:",
                ["Stats.lblDeadHosts"] = "Dead Hosts:",
                ["Stats.lblHostsWithPorts"] = "Hosts with Open Ports:",
                ["Stats.lblTotalOpenPorts"] = "Total Open Ports:",
                ["Stats.lblAvgPing"] = "Average Ping:",
                ["Stats.lblMinPing"] = "Min Ping:",
                ["Stats.lblMaxPing"] = "Max Ping:",
                ["Stats.lblDuration"] = "Duration:",
                ["Stats.lblStartTime"] = "Start Time:",
                ["Stats.lblEndTime"] = "End Time:",

                // About
                ["About.WindowTitle"] = "About PSI IP Scanner",
                ["About.Title"] = "PSI IP Scanner",
                ["About.Version"] = "Version 1.0",
                ["About.Description"] = "A fast and lightweight IP scanner built with C# and WinForms.",
                ["About.Copyright"] = "© 2024 PSI IP Scanner. All rights reserved.",
                ["About.btnClose"] = "Close",

                // Favorites
                ["Favorites.Title"] = "Scan Profiles",
                ["Favorites.lblInfo"] = "Select a profile to load:",
                ["Favorites.ColName"] = "Name",
                ["Favorites.ColIPRange"] = "IP Range",
                ["Favorites.ColPorts"] = "Ports",
                ["Favorites.btnLoad"] = "Load",
                ["Favorites.btnAdd"] = "Add Current",
                ["Favorites.btnRemove"] = "Remove",
                ["Favorites.btnClose"] = "Close",
                ["Favorites.ConfirmRemove"] = "Confirm Remove",
                ["Favorites.ConfirmRemoveMsg"] = "Remove profile '{0}'?",

                // Profiles
                ["Profiles.Title"] = "Scan Profiles",
                ["Profiles.lblInfo"] = "Select a profile to load or save current settings:",
                ["Profiles.ColName"] = "Name",
                ["Profiles.ColIPRange"] = "IP Range",
                ["Profiles.ColPorts"] = "Ports",
                ["Profiles.ColSettings"] = "Settings",
                ["Profiles.btnLoad"] = "Load",
                ["Profiles.btnAdd"] = "Save Current",
                ["Profiles.btnRemove"] = "Remove",
                ["Profiles.btnClose"] = "Close",
                ["Profiles.SaveTitle"] = "Save Profile",
                ["Profiles.lblProfileName"] = "Name:",
                ["Profiles.btnOK"] = "OK",
                ["Profiles.btnCancel"] = "Cancel",
                ["Profiles.ConfirmDelete"] = "Confirm Delete",
                ["Profiles.ConfirmDeleteMsg"] = "Delete profile '{0}'?",

                // Fetchers
                ["Fetchers.Title"] = "Select Fetchers",
                ["Fetchers.lblAvailable"] = "Available Columns:",
                ["Fetchers.lblSelected"] = "Selected Columns:",
                ["Fetchers.btnAdd"] = ">",
                ["Fetchers.btnRemove"] = "<",
                ["Fetchers.btnUp"] = "↑",
                ["Fetchers.btnDown"] = "↓",
                ["Fetchers.lblDescInitial"] = "Select a column to see its description.",
                ["Fetchers.lblHint"] = "Drag columns to reorder. Selected columns will appear in the results table.",
                ["Fetchers.btnOK"] = "OK",
                ["Fetchers.btnCancel"] = "Cancel",
                ["Fetchers.ColAddDesc"] = "{0}: {1}",
                ["Fetchers.ColPosDesc"] = "{0}: {1} (Position {2}/{3})",

                // Preferences
                ["Prefs.Title"] = "Preferences",
                ["Prefs.TabScanning"] = "Scanning",
                ["Prefs.TabPorts"] = "Ports",
                ["Prefs.TabDisplay"] = "Display",
                ["Prefs.btnDefault"] = "Reset Defaults",
                ["Prefs.btnOK"] = "OK",
                ["Prefs.btnCancel"] = "Cancel",
                ["Prefs.lblThreads"] = "Max Threads:",
                ["Prefs.lblThreadDelay"] = "Thread Delay (ms):",
                ["Prefs.lblPingTimeout"] = "Ping Timeout (ms):",
                ["Prefs.lblPingCount"] = "Ping Count:",
                ["Prefs.chkResolveHostname"] = "Resolve Hostnames",
                ["Prefs.lblDnsTimeout"] = "DNS Timeout (ms):",
                ["Prefs.chkResolveMac"] = "Resolve MAC Addresses",
                ["Prefs.chkScanPorts"] = "Scan Ports",
                ["Prefs.chkScanDeadHosts"] = "Scan Dead Hosts",
                ["Prefs.lblPortSelection"] = "Default port selection:",
                ["Prefs.lblPresets"] = "Quick Presets:",
                ["Prefs.lblPortTimeout"] = "Port Timeout (ms):",
                ["Prefs.chkAdaptPortTimeout"] = "Adaptive Port Timeout",
                ["Prefs.lblMinPortTimeout"] = "Min Port Timeout (ms):",
                ["Prefs.lblDisplayFilter"] = "Default Display Filter:",
                ["Prefs.FilterAll"] = "All Hosts",
                ["Prefs.FilterAlive"] = "Alive Hosts Only",
                ["Prefs.FilterDead"] = "Dead Hosts Only",
                ["Prefs.chkShowGridLines"] = "Show Grid Lines",
                ["Prefs.chkFullRowSelect"] = "Full Row Select",
                ["Prefs.chkAskConfirm"] = "Ask Confirmation Before Scan",

                // Subnet Calculator
                ["SubnetCalc.WindowTitle"] = "Subnet Calculator",
                ["SubnetCalc.Title"] = "Subnet Calculator",
                ["SubnetCalc.lblIp"] = "IP Address:",
                ["SubnetCalc.lblCidrSlash"] = "/",
                ["SubnetCalc.btnCalculate"] = "Calculate",
                ["SubnetCalc.btnClear"] = "Clear",
                ["SubnetCalc.grpResults"] = "Results",
                ["SubnetCalc.NetworkAddress"] = "Network Address:",
                ["SubnetCalc.BroadcastAddress"] = "Broadcast Address:",
                ["SubnetCalc.FirstUsable"] = "First Usable IP:",
                ["SubnetCalc.LastUsable"] = "Last Usable IP:",
                ["SubnetCalc.TotalHosts"] = "Total Hosts:",
                ["SubnetCalc.SubnetMask"] = "Subnet Mask:",
                ["SubnetCalc.WildcardMask"] = "Wildcard Mask:",
                ["SubnetCalc.IPClass"] = "IP Class:",
                ["SubnetCalc.TypeLabel"] = "Type:",
                ["SubnetCalc.Private"] = "Private",
                ["SubnetCalc.Public"] = "Public",
                ["SubnetCalc.ClassD"] = "Multicast",
                ["SubnetCalc.ClassE"] = "Reserved",
                ["SubnetCalc.grpBinary"] = "Binary Representation",
                ["SubnetCalc.BinaryIP"] = "IP:",
                ["SubnetCalc.BinaryMask"] = "Mask:",
                ["SubnetCalc.BinaryNetwork"] = "Network:",
                ["SubnetCalc.btnCopy"] = "Copy",
                ["SubnetCalc.btnUseInScan"] = "Use in Scan",
                ["SubnetCalc.InvalidIP"] = "Please enter a valid IP address.",
                ["SubnetCalc.InvalidCIDR"] = "Please enter a valid CIDR prefix (0-32).",
                ["SubnetCalc.Error"] = "Error",
                ["SubnetCalc.Info"] = "Info",
                ["SubnetCalc.CopiedToClipboard"] = "Copied to clipboard",
                ["SubnetCalc.NetworkTooSmall"] = "Network too small for scanning.",
                ["SubnetCalc.CopyText"] = "Network: {0}/{1}\nBroadcast: {2}\nRange: {3} - {4}\nTotal Hosts: {5}\nMask: {6}\nWildcard: {7}"
            };
        }
    }
}
