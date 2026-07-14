using System.Diagnostics;
using System.Drawing.Drawing2D;
using PSI_IP_Scanner.Export;
using PSI_IP_Scanner.Models;
using PSI_IP_Scanner.Services;

namespace PSI_IP_Scanner
{
    public partial class Form1 : Form
    {
        private readonly ScannerEngine _scanner;
        private readonly NetworkService _networkService;
        private readonly CsvExporter _csvExporter;
        private readonly TxtExporter _txtExporter;
        private readonly XmlExporter _xmlExporter;
        private readonly JsonExporter _jsonExporter;
        private readonly FavoritesService _favoritesService;
        private readonly ProfilesService _profilesService;
        private readonly FetchersService _fetchersService;
        private readonly PreferencesService _preferencesService;
        private readonly HistoryService _historyService;
        private readonly List<HostInfo> _scanResults;
        private DisplayFilter _displayFilter = DisplayFilter.AllHosts;
        private DateTime _scanStartTime;
        private System.Windows.Forms.Timer? _elapsedTimer;
        private System.Windows.Forms.Timer? _pollTimer;

        public Form1()
        {
            InitializeComponent();
            CreateStatusImages();
            LoadFlagImages();
            LoadMenuIcons();
            LoadAppIcon();
            EnableDoubleBuffering(listViewResults);

            _scanner = new ScannerEngine();
            _networkService = new NetworkService();
            _csvExporter = new CsvExporter();
            _txtExporter = new TxtExporter();
            _xmlExporter = new XmlExporter();
            _jsonExporter = new JsonExporter();
            _favoritesService = new FavoritesService();
            _profilesService = new ProfilesService();
            _fetchersService = new FetchersService();
            _preferencesService = new PreferencesService();
            _historyService = new HistoryService();
            _scanResults = new List<HostInfo>();

            LocalizationHelper.Load(_preferencesService.Get().Language);
            ApplyForm1Localization();

            ApplyPreferences(_preferencesService.Get());

            _scanner.ScanCompleted += Scanner_ScanCompleted;
            _scanner.ErrorOccurred += Scanner_ErrorOccurred;

            // Auto-resize columns on form resize
            this.Resize += (s, e) => ResizeColumns();
            this.listViewResults.Resize += (s, e) => ResizeColumns();

            // Quick search filter
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // CIDR: apply on Enter or Leave
            txtCidr.KeyDown += TxtCidr_KeyDown;
            txtCidr.Leave += TxtCidr_Leave;

            // Auto-detect CIDR paste in Start IP (e.g. 192.168.1.0/24)
            txtStartIp.Leave += TxtStartIp_Leave;

            // Quick Copy: Ctrl+Shift+C
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.Control && e.Shift && e.KeyCode == Keys.C)
                {
                    CopySelectedIpsWithPorts();
                    e.Handled = true;
                }
            };

            DetectNetwork();
        }

        private void CreateStatusImages()
        {
            imageListStatus.Images.Clear();

            var bmpGreen = new Bitmap(12, 12);
            using (var g = Graphics.FromImage(bmpGreen))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                var brush = new SolidBrush(Color.Green);
                g.FillEllipse(brush, 0, 0, 11, 11);
                brush.Dispose();
            }

            var bmpRed = new Bitmap(12, 12);
            using (var g = Graphics.FromImage(bmpRed))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                var brush = new SolidBrush(Color.Red);
                g.FillEllipse(brush, 0, 0, 11, 11);
                brush.Dispose();
            }

            imageListStatus.Images.Add(bmpGreen);
            imageListStatus.Images.Add(bmpRed);
        }

        private void LoadFlagImages()
        {
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            imageListFlags.Images.Clear();

            using (var stream = assembly.GetManifestResourceStream("PSI_IP_Scanner.Resources.flag_en.png"))
                if (stream != null)
                    imageListFlags.Images.Add("flag_en", Image.FromStream(stream));

            using (var stream = assembly.GetManifestResourceStream("PSI_IP_Scanner.Resources.flag_fr.png"))
                if (stream != null)
                    imageListFlags.Images.Add("flag_fr", Image.FromStream(stream));

            using (var stream = assembly.GetManifestResourceStream("PSI_IP_Scanner.Resources.flag_de.png"))
                if (stream != null)
                    imageListFlags.Images.Add("flag_de", Image.FromStream(stream));

            using (var stream = assembly.GetManifestResourceStream("PSI_IP_Scanner.Resources.flag_es.png"))
                if (stream != null)
                    imageListFlags.Images.Add("flag_es", Image.FromStream(stream));

            using (var stream = assembly.GetManifestResourceStream("PSI_IP_Scanner.Resources.flag_it.png"))
                if (stream != null)
                    imageListFlags.Images.Add("flag_it", Image.FromStream(stream));

            using (var stream = assembly.GetManifestResourceStream("PSI_IP_Scanner.Resources.flag_pt.png"))
                if (stream != null)
                    imageListFlags.Images.Add("flag_pt", Image.FromStream(stream));

            using (var stream = assembly.GetManifestResourceStream("PSI_IP_Scanner.Resources.flag_nl.png"))
                if (stream != null)
                    imageListFlags.Images.Add("flag_nl", Image.FromStream(stream));

            using (var stream = assembly.GetManifestResourceStream("PSI_IP_Scanner.Resources.flag_ru.png"))
                if (stream != null)
                    imageListFlags.Images.Add("flag_ru", Image.FromStream(stream));

            using (var stream = assembly.GetManifestResourceStream("PSI_IP_Scanner.Resources.flag_zh.png"))
                if (stream != null)
                    imageListFlags.Images.Add("flag_zh", Image.FromStream(stream));

            using (var stream = assembly.GetManifestResourceStream("PSI_IP_Scanner.Resources.flag_ja.png"))
                if (stream != null)
                    imageListFlags.Images.Add("flag_ja", Image.FromStream(stream));

            menuLangEnglish.Image = imageListFlags.Images["flag_en"];
            menuLangFrench.Image = imageListFlags.Images["flag_fr"];
            menuLangGerman.Image = imageListFlags.Images["flag_de"];
            menuLangSpanish.Image = imageListFlags.Images["flag_es"];
            menuLangItalian.Image = imageListFlags.Images["flag_it"];
            menuLangPortuguese.Image = imageListFlags.Images["flag_pt"];
            menuLangDutch.Image = imageListFlags.Images["flag_nl"];
            menuLangRussian.Image = imageListFlags.Images["flag_ru"];
            menuLangChinese.Image = imageListFlags.Images["flag_zh"];
            menuLangJapanese.Image = imageListFlags.Images["flag_ja"];
        }

        private void LoadMenuIcons()
        {
            fileMenu.Image = Properties.Resources.menu_file;
            menuSelectPorts.Image = Properties.Resources.menu_ports;
            menuFavorites.Image = Properties.Resources.menu_favorites;
            menuExportCsv.Image = Properties.Resources.menu_csv;
            menuExportTxt.Image = Properties.Resources.menu_txt;
            menuExportXml.Image = Properties.Resources.menu_xml;
            menuExportJson.Image = Properties.Resources.menu_json;
            menuExportHtml.Image = Properties.Resources.menu_html;
            menuExportSelection.Image = Properties.Resources.menu_export;
            menuExit.Image = Properties.Resources.menu_exit;

            scanMenu.Image = Properties.Resources.menu_scan;
            menuStartScan.Image = Properties.Resources.menu_scan;
            menuStopScan.Image = Properties.Resources.menu_stop;
            menuRescanSelected.Image = Properties.Resources.menu_rescan;
            menuDeleteSelected.Image = Properties.Resources.menu_delete;
            menuCopyIp.Image = Properties.Resources.menu_copy;
            menuCopyIpPorts.Image = Properties.Resources.menu_copy;
            menuWakeOnLan.Image = Properties.Resources.menu_wol;
            menuHistory.Image = Properties.Resources.menu_history;

            toolsMenu.Image = Properties.Resources.menu_tools;
            menuPreferences.Image = Properties.Resources.menu_prefs;
            menuFetchers.Image = Properties.Resources.menu_ports;
            menuSelectAlive.Image = Properties.Resources.menu_alive;
            menuSelectDead.Image = Properties.Resources.menu_dead;
            menuSelectWithPorts.Image = Properties.Resources.menu_filter;
            menuSelectWithoutPorts.Image = Properties.Resources.menu_filter;
            menuSelectInvert.Image = Properties.Resources.menu_invert;
            menuScanStats.Image = Properties.Resources.menu_stats;
            menuSubnetCalc.Image = Properties.Resources.menu_subnet;
            menuLanguage.Image = Properties.Resources.menu_language;

            helpMenu.Image = Properties.Resources.menu_about;
            menuAbout.Image = Properties.Resources.menu_about;
            menuWebsite.Image = Properties.Resources.menu_website;
            menuFaq.Image = Properties.Resources.menu_faq;
            menuReportIssue.Image = Properties.Resources.menu_bug;

            ctxCopyIp.Image = Properties.Resources.menu_copy;
            ctxCopyAll.Image = Properties.Resources.menu_copy;
            ctxRescan.Image = Properties.Resources.menu_rescan;
            ctxDelete.Image = Properties.Resources.menu_delete;
            ctxOpenHttp.Image = Properties.Resources.menu_browser;
            ctxTelnet.Image = Properties.Resources.menu_terminal;
        }

        private void LoadAppIcon()
        {
            Icon = Properties.Resources.app_icon;
        }

        private void ApplyForm1Localization()
        {
            Text = LocalizationHelper.Get("FormTitle");

            fileMenu.Text = LocalizationHelper.Get("Menu.File");
            menuSelectPorts.Text = LocalizationHelper.Get("Menu.SelectPorts");
            menuFavorites.Text = LocalizationHelper.Get("Menu.Profiles");
            menuExportCsv.Text = LocalizationHelper.Get("Menu.ExportCsv");
            menuExportTxt.Text = LocalizationHelper.Get("Menu.ExportTxt");
            menuExportXml.Text = LocalizationHelper.Get("Menu.ExportXml");
            menuExportJson.Text = LocalizationHelper.Get("Menu.ExportJson");
            menuExportHtml.Text = LocalizationHelper.Get("Menu.ExportHtml");
            menuExportSelection.Text = LocalizationHelper.Get("Menu.ExportSelection");
            menuExit.Text = LocalizationHelper.Get("Menu.Exit");

            scanMenu.Text = LocalizationHelper.Get("Menu.Scan");
            menuStartScan.Text = LocalizationHelper.Get("Menu.StartScan");
            menuStopScan.Text = LocalizationHelper.Get("Menu.StopScan");
            menuRescanSelected.Text = LocalizationHelper.Get("Menu.RescanSelected");
            menuDeleteSelected.Text = LocalizationHelper.Get("Menu.DeleteSelected");
            menuCopyIp.Text = LocalizationHelper.Get("Menu.CopyIp");
            menuCopyIpPorts.Text = LocalizationHelper.Get("Menu.CopyIpPorts");
            menuWakeOnLan.Text = LocalizationHelper.Get("Menu.WakeOnLan");
            menuHistory.Text = LocalizationHelper.Get("Menu.History");

            toolsMenu.Text = LocalizationHelper.Get("Menu.Tools");
            menuPreferences.Text = LocalizationHelper.Get("Menu.Preferences");
            menuFetchers.Text = LocalizationHelper.Get("Menu.Fetchers");
            menuSelectAlive.Text = LocalizationHelper.Get("Menu.SelectAlive");
            menuSelectDead.Text = LocalizationHelper.Get("Menu.SelectDead");
            menuSelectWithPorts.Text = LocalizationHelper.Get("Menu.SelectWithPorts");
            menuSelectWithoutPorts.Text = LocalizationHelper.Get("Menu.SelectWithoutPorts");
            menuSelectInvert.Text = LocalizationHelper.Get("Menu.SelectInvert");
            menuScanStats.Text = LocalizationHelper.Get("Menu.ScanStats");
            menuSubnetCalc.Text = LocalizationHelper.Get("Menu.SubnetCalc");
            menuLanguage.Text = LocalizationHelper.Get("Menu.Language");
            menuLangEnglish.Text = LocalizationHelper.Get("Menu.English");
            menuLangFrench.Text = LocalizationHelper.Get("Menu.French");
            menuLangGerman.Text = LocalizationHelper.Get("Menu.German");
            menuLangSpanish.Text = LocalizationHelper.Get("Menu.Spanish");
            menuLangItalian.Text = LocalizationHelper.Get("Menu.Italian");
            menuLangPortuguese.Text = LocalizationHelper.Get("Menu.Portuguese");
            menuLangDutch.Text = LocalizationHelper.Get("Menu.Dutch");
            menuLangRussian.Text = LocalizationHelper.Get("Menu.Russian");
            menuLangChinese.Text = LocalizationHelper.Get("Menu.Chinese");
            menuLangJapanese.Text = LocalizationHelper.Get("Menu.Japanese");

            helpMenu.Text = LocalizationHelper.Get("Menu.Help");
            menuAbout.Text = LocalizationHelper.Get("Menu.About");
            menuWebsite.Text = LocalizationHelper.Get("Menu.Website");
            menuFaq.Text = LocalizationHelper.Get("Menu.FAQ");
            menuReportIssue.Text = LocalizationHelper.Get("Menu.ReportIssue");


            lblStartIp.Text = LocalizationHelper.Get("Label.IPRange");
            lblEndIp.Text = LocalizationHelper.Get("Label.To");
            lblCidr.Text = LocalizationHelper.Get("Label.CIDR");
            lblPorts.Text = LocalizationHelper.Get("Label.Ports");
            lblThreads.Text = LocalizationHelper.Get("Label.Threads");
            lblTimeout.Text = LocalizationHelper.Get("Label.Timeout");
            lblSearch.Text = LocalizationHelper.Get("Label.Search");

            chkResolveHostname.Text = LocalizationHelper.Get("Checkbox.ResolveHostnames");
            chkResolveMac.Text = LocalizationHelper.Get("Checkbox.ResolveMAC");
            chkScanPorts.Text = LocalizationHelper.Get("Checkbox.ScanPorts");

            colIp.Text = LocalizationHelper.Get("Column.IPAddress");
            colPing.Text = LocalizationHelper.Get("Column.Ping");
            colHostname.Text = LocalizationHelper.Get("Column.Hostname");
            colMac.Text = LocalizationHelper.Get("Column.MACAddress");
            colVendor.Text = LocalizationHelper.Get("Column.Vendor");
            colPorts.Text = LocalizationHelper.Get("Column.OpenPorts");

            ctxCopyIp.Text = LocalizationHelper.Get("Context.CopyIP");
            ctxCopyAll.Text = LocalizationHelper.Get("Context.CopyAll");
            ctxRescan.Text = LocalizationHelper.Get("Context.Rescan");
            ctxDelete.Text = LocalizationHelper.Get("Context.Delete");
            ctxOpenHttp.Text = LocalizationHelper.Get("Context.OpenHTTP");
            ctxTelnet.Text = LocalizationHelper.Get("Context.Telnet");

            txtCidr.PlaceholderText = LocalizationHelper.Get("Placeholder.CIDR");
            txtSearch.PlaceholderText = LocalizationHelper.Get("Placeholder.Search");

            btnDetect.Text = LocalizationHelper.Get("Button.Detect");
            btnDetect.Image = Properties.Resources.menu_scan;
            btnScan.Text = LocalizationHelper.Get("Button.Scan");
            btnScan.Image = Properties.Resources.menu_scan;
            btnStop.Text = LocalizationHelper.Get("Button.Stop");
            btnStop.Image = Properties.Resources.menu_stop;

            lblStatus.Text = LocalizationHelper.Get("Status.Ready");
            lblAlive.Text = LocalizationHelper.Get("Status.Alive", 0);
            lblDead.Text = LocalizationHelper.Get("Status.Dead", 0);
            lblTotal.Text = LocalizationHelper.Get("Status.Total", 0, 0);
            lblTime.Text = LocalizationHelper.Get("Status.Time", 0);
        }

        private void EnableDoubleBuffering(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, control, new object[] { true });
        }

        private void DetectNetwork()
        {
            var network = _networkService.DetectLocalNetwork();
            if (network != null)
            {
                txtStartIp.Text = network.StartIp;
                txtEndIp.Text = network.EndIp;
                lblNetworkInfo.Text = $"  Network: {network.NetworkName} | {network.CidrNotation} | Gateway: {network.Gateway} | Range: {network.StartIp} - {network.EndIp} ({network.TotalHosts} hosts)";
            }
            else
            {
                lblNetworkInfo.Text = "  Network: Could not detect. Enter IP range manually.";
            }
        }

        private void ResizeColumns()
        {
            if (listViewResults.Columns.Count < 2) return;

            int totalWidth = listViewResults.ClientSize.Width;
            int fixedWidth = 22 + 130 + 60 + 180 + 170 + 180; // Status + IP + Ping + Hostname + MAC + Vendor
            int portsWidth = totalWidth - fixedWidth;

            if (portsWidth < 100) portsWidth = 100;

            this.colPorts.Width = portsWidth;
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim().ToLowerInvariant();
            listViewResults.BeginUpdate();
            listViewResults.Items.Clear();

            foreach (var host in _scanResults)
            {
                if (string.IsNullOrEmpty(query))
                {
                    AddHostToListView(host);
                    continue;
                }

                bool match = host.IpAddress.ToLowerInvariant().Contains(query)
                     || host.Hostname.ToLowerInvariant().Contains(query)
                     || host.MacAddress.ToLowerInvariant().Contains(query)
                     || host.MacVendor.ToLowerInvariant().Contains(query)
                     || host.OpenPortsString.ToLowerInvariant().Contains(query);

                if (match)
                    AddHostToListView(host);
            }
            listViewResults.EndUpdate();
        }

        private void TxtCidr_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            ApplyCidrInput();
        }

        private void TxtCidr_Leave(object? sender, EventArgs e)
        {
            ApplyCidrInput();
        }

        private void ApplyCidrInput()
        {
            var text = txtCidr.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;

            int slashIndex = text.IndexOf('/');
            if (slashIndex < 0)
            {
                MessageBox.Show("Invalid CIDR format. Use: IP/prefix (e.g. 192.168.1.0/24)", "CIDR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ipPart = text[..slashIndex];
            var prefixPart = text[(slashIndex + 1)..];

            if (!IsValidIp(ipPart) || !int.TryParse(prefixPart, out int prefix) || prefix < 1 || prefix > 32)
            {
                MessageBox.Show("Invalid CIDR. Use: IP/prefix (e.g. 192.168.1.0/24)", "CIDR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var parts = ipPart.Split('.');
            uint ipNum = (uint)(int.Parse(parts[0]) << 24 | int.Parse(parts[1]) << 16 | int.Parse(parts[2]) << 8 | int.Parse(parts[3]));
            uint mask = prefix == 0 ? 0 : ~((1u << (32 - prefix)) - 1);
            uint network = ipNum & mask;
            uint broadcast = network | ~mask;

            if (prefix >= 31)
            {
                txtStartIp.Text = UInt32ToIp(network);
                txtEndIp.Text = UInt32ToIp(broadcast);
            }
            else
            {
                txtStartIp.Text = UInt32ToIp(network + 1);
                txtEndIp.Text = UInt32ToIp(broadcast - 1);
            }
            lblStatus.Text = $" CIDR /{prefix}: {UInt32ToIp(network)} → {UInt32ToIp(broadcast)} ({broadcast - network + 1} addresses)";
        }

        private void TxtStartIp_Leave(object? sender, EventArgs e)
        {
            var text = txtStartIp.Text.Trim();
            int slashIndex = text.IndexOf('/');
            if (slashIndex < 0) return;

            var ipPart = text[..slashIndex];
            var prefixPart = text[(slashIndex + 1)..];

            if (!IsValidIp(ipPart) || !int.TryParse(prefixPart, out int prefix) || prefix < 1 || prefix > 32)
                return;

            txtStartIp.Text = ipPart;
            txtCidr.Text = $"{ipPart}/{prefixPart}";
            ApplyCidrInput();
        }

        private static uint IpToUInt32(byte[] bytes)
        {
            return ((uint)bytes[0] << 24) | ((uint)bytes[1] << 16) | ((uint)bytes[2] << 8) | bytes[3];
        }

        private static string UInt32ToIp(uint ip)
        {
            return $"{(ip >> 24) & 0xFF}.{(ip >> 16) & 0xFF}.{(ip >> 8) & 0xFF}.{ip & 0xFF}";
        }

        private void BtnDetect_Click(object? sender, EventArgs e)
        {
            DetectNetwork();
        }

        // Scan methods
        private void BtnScan_Click(object? sender, EventArgs e)
        {
            StartScan();
        }

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            StopScan();
        }

        private async void StartScan()
        {
            if (_scanner.IsScanning)
                return;

            if (!ValidateInputs())
                return;

            var prefs = _preferencesService.Get();
            if (prefs.AskScanConfirmation)
            {
                var confirm = MessageBox.Show(
                    "Do you want to start a new scan?",
                    "Confirm Scan",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes)
                    return;
            }

            int hostCount = CalculateHostCount(txtStartIp.Text.Trim(), txtEndIp.Text.Trim());

            if (hostCount > 1024)
            {
                var result = MessageBox.Show(
                    $"You are about to scan {hostCount:N0} hosts.\n\n" +
                    $"This may take a long time depending on your settings.\n" +
                    $"Estimated time: ~{EstimateScanTime(hostCount)}\n\n" +
                    $"Do you want to continue?",
                    "Large Network Warning",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;
            }

            var options = CreateScanOptions();

            _scanResults.Clear();
            listViewResults.Items.Clear();
            txtSearch.Clear();
            progressBar.Value = 0;
            progressBar.Maximum = 100;

            _scanStartTime = DateTime.Now;

            _elapsedTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _elapsedTimer.Tick += (s, e) =>
            {
                var elapsed = DateTime.Now - _scanStartTime;
                lblTime.Text = $" Time: {elapsed.TotalSeconds:F0}s ";
            };
            _elapsedTimer.Start();

            _pollTimer = new System.Windows.Forms.Timer { Interval = 10 };
            _pollTimer.Tick += PollTimer_Tick;
            _pollTimer.Start();

            SetScanningState(true);
            lblStatus.Text = "Scanning...";

            try
            {
                await _scanner.StartScanAsync(options);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Scan error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopScan()
        {
            _scanner.StopScan();
            StopPollTimer();
            SetScanningState(false);
            lblStatus.Text = "Scan stopped";
        }

        private void StopPollTimer()
        {
            _pollTimer?.Stop();
            _pollTimer?.Dispose();
            _pollTimer = null;
            _elapsedTimer?.Stop();
            _elapsedTimer?.Dispose();
            _elapsedTimer = null;
        }

        private void PollTimer_Tick(object? sender, EventArgs e)
        {
            if (_scanner == null) return;

            try
            {
                int added = 0;
                listViewResults.BeginUpdate();
                while (_scanner.TryDequeue(out var host) && host != null)
                {
                    _scanResults.Add(host);

                    bool show = _displayFilter switch
                    {
                        DisplayFilter.AliveHostsOnly => host.IsAlive,
                        DisplayFilter.DeadHostsOnly => !host.IsAlive,
                        _ => true
                    };

                    if (show)
                        AddHostToListView(host);

                    added++;
                }
                listViewResults.EndUpdate();

                var progress = _scanner.GetCurrentProgress();
                if (progress.TotalHosts > 0)
                {
                    int pct = Math.Clamp(progress.PercentComplete, 0, progressBar.Maximum);
                    progressBar.Value = pct;
                    lblAlive.Text = $" ● Alive: {progress.AliveHosts} ";
                    lblDead.Text = $" ● Dead: {progress.DeadHosts} ";
                    lblTotal.Text = $" Total: {progress.ScannedHosts}/{progress.TotalHosts} ";
                }
            }
            catch { }
        }

        private bool ValidateInputs()
        {
            if (!IsValidIp(txtStartIp.Text))
            {
                MessageBox.Show("Invalid start IP address.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStartIp.Focus();
                return false;
            }

            if (!IsValidIp(txtEndIp.Text))
            {
                MessageBox.Show("Invalid end IP address.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEndIp.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidIp(string ip)
        {
            return System.Net.IPAddress.TryParse(ip, out _);
        }

        private int CalculateHostCount(string startIp, string endIp)
        {
            if (!System.Net.IPAddress.TryParse(startIp, out var start) ||
                !System.Net.IPAddress.TryParse(endIp, out var end))
                return 0;

            uint startUint = IpToUInt32(start.GetAddressBytes());
            uint endUint = IpToUInt32(end.GetAddressBytes());

            if (endUint < startUint)
                (startUint, endUint) = (endUint, startUint);

            return (int)(endUint - startUint + 1);
        }

        private string EstimateScanTime(int hostCount)
        {
            int threads = (int)numThreads.Value;
            int timeout = (int)numTimeout.Value;

            // Estimate: each thread scans one host at a time
            // Time per batch = timeout (in ms)
            // Number of batches = hostCount / threads
            double secondsPerBatch = timeout / 1000.0;
            double batches = (double)hostCount / threads;
            double totalSeconds = batches * secondsPerBatch;

            if (totalSeconds < 60)
                return $"~{totalSeconds:F0} seconds";
            else if (totalSeconds < 3600)
                return $"~{totalSeconds / 60:F1} minutes";
            else
                return $"~{totalSeconds / 3600:F1} hours";
        }

        private ScanOptions CreateScanOptions()
        {
            var ports = ParsePorts(txtPorts.Text);
            var prefs = _preferencesService.Get();

            return new ScanOptions
            {
                StartIp = txtStartIp.Text.Trim(),
                EndIp = txtEndIp.Text.Trim(),
                Ports = ports,
                ResolveHostname = chkResolveHostname.Checked,
                ResolveMac = chkResolveMac.Checked,
                ScanPorts = chkScanPorts.Checked,
                MaxThreads = (int)numThreads.Value,
                Timeout = (int)numTimeout.Value,
                ThreadDelay = prefs.ThreadDelay,
                PingCount = prefs.PingCount,
                PortTimeout = prefs.PortTimeout,
                AdaptPortTimeout = prefs.AdaptPortTimeout,
                MinPortTimeout = prefs.MinPortTimeout,
                ScanDeadHosts = prefs.ScanDeadHosts,
                DnsTimeout = prefs.DnsTimeout
            };
        }

        private int[] ParsePorts(string portsText)
        {
            var ports = new List<int>();
            var parts = portsText.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                if (int.TryParse(part.Trim(), out int port) && port > 0 && port <= 65535)
                {
                    ports.Add(port);
                }
            }

            return ports.ToArray();
        }

        private void SetScanningState(bool scanning)
        {
            btnScan.Enabled = !scanning;
            btnStop.Enabled = scanning;
            menuStartScan.Enabled = !scanning;
            menuStopScan.Enabled = scanning;
            txtStartIp.Enabled = !scanning;
            txtEndIp.Enabled = !scanning;
            txtPorts.Enabled = !scanning;
            numThreads.Enabled = !scanning;
            numTimeout.Enabled = !scanning;
            btnDetect.Enabled = !scanning;
        }

        private void AddHostToListView(HostInfo host)
        {
            var item = new ListViewItem
            {
                ImageIndex = host.IsAlive ? 0 : 1,
                Text = string.Empty
            };

            item.SubItems.Add(host.IpAddress);
            item.SubItems.Add(host.IsAlive ? $"{host.PingTime} ms" : "");
            item.SubItems.Add(host.Hostname);
            item.SubItems.Add(host.MacAddress);
            item.SubItems.Add(host.MacVendor);
            item.SubItems.Add(host.OpenPortsString);
            item.Tag = host;

            listViewResults.Items.Add(item);
        }

        private void Scanner_ScanCompleted()
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => Scanner_ScanCompleted());
                return;
            }

            try
            {
                StopPollTimer();
                PollTimer_Tick(null!, EventArgs.Empty);

                listViewResults.ListViewItemSorter = new ListViewItemComparer(1, SortOrder.Ascending);
                listViewResults.Sort();

                SetScanningState(false);

                var elapsed = DateTime.Now - _scanStartTime;
                lblStatus.Text = $"Scan completed in {elapsed.TotalSeconds:F1}s - {_scanResults.Count(h => h.IsAlive)} hosts alive";

                var historyEntry = new ScanHistoryEntry
                {
                    StartIp = txtStartIp.Text.Trim(),
                    EndIp = txtEndIp.Text.Trim(),
                    Ports = txtPorts.Text.Trim(),
                    AliveHosts = _scanResults.Count(h => h.IsAlive),
                    TotalHosts = _scanResults.Count,
                    ScanDate = _scanStartTime,
                    Duration = $"{elapsed.TotalSeconds:F1}s",
                    Results = new List<HostInfo>(_scanResults)
                };
                _historyService.Add(historyEntry);
            }
            catch { }
        }

        private void Scanner_ErrorOccurred(string error)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => Scanner_ErrorOccurred(error));
                return;
            }

            try
            {
                lblStatus.Text = error;
            }
            catch { }
        }

        private void ListViewResults_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int selected = listViewResults.SelectedItems.Count;
            if (selected > 0)
            {
                lblStatus.Text = $" {selected} host(s) selected";
            }
        }

        // Menu handlers
        private void MenuSelectPorts_Click(object? sender, EventArgs e)
        {
            txtPorts.Focus();
            txtPorts.SelectAll();
        }

        private void MenuExit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void MenuAbout_Click(object? sender, EventArgs e)
        {
            var aboutForm = new AboutForm();
            aboutForm.ShowDialog(this);
        }

        private void MenuWebsite_Click(object? sender, EventArgs e)
        {
            OpenUrl("https://github.com/anomalyco/opencode");
        }

        private void MenuFaq_Click(object? sender, EventArgs e)
        {
            OpenUrl("https://angryip.org/documentation/");
        }

        private void MenuReportIssue_Click(object? sender, EventArgs e)
        {
            OpenUrl("https://github.com/anomalyco/opencode/issues");
        }

        private void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch { }
        }

        // Favorites
        private void MenuFavorites_Click(object? sender, EventArgs e)
        {
            using var form = new FavoritesForm(_favoritesService.GetAll());
            var result = form.ShowDialog(this);

            if (result == DialogResult.OK && form.SelectedFavorite != null)
            {
                LoadFavorite(form.SelectedFavorite);
            }
            else if (result == DialogResult.Yes && form.Tag as string == "ADD")
            {
                AddFavorite();
            }
        }

        private void LoadFavorite(FavoriteScan fav)
        {
            txtStartIp.Text = fav.StartIp;
            txtEndIp.Text = fav.EndIp;
            txtPorts.Text = fav.Ports;
            chkResolveHostname.Checked = fav.ResolveHostname;
            chkResolveMac.Checked = fav.ResolveMac;
            chkScanPorts.Checked = fav.ScanPorts;
            numThreads.Value = fav.Threads;
            numTimeout.Value = fav.Timeout;
            lblStatus.Text = $"Loaded favorite: {fav.Name}";
        }

        private void AddFavorite()
        {
            using var inputForm = new Form
            {
                Text = "Add Favorite",
                Size = new Size(350, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lbl = new Label { Text = "Name:", Location = new Point(12, 15), AutoSize = true };
            var txtName = new TextBox
            {
                Location = new Point(80, 12),
                Size = new Size(240, 25),
                Text = $"{txtStartIp.Text} - {txtEndIp.Text}"
            };

            var btnOK = new Button
            {
                Text = "OK",
                Location = new Point(140, 55),
                Size = new Size(80, 28),
                DialogResult = DialogResult.OK
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(230, 55),
                Size = new Size(80, 28),
                DialogResult = DialogResult.Cancel
            };

            inputForm.Controls.AddRange(new Control[] { lbl, txtName, btnOK, btnCancel });
            inputForm.AcceptButton = btnOK;
            inputForm.CancelButton = btnCancel;

            if (inputForm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(txtName.Text))
            {
                var fav = new FavoriteScan
                {
                    Name = txtName.Text.Trim(),
                    StartIp = txtStartIp.Text.Trim(),
                    EndIp = txtEndIp.Text.Trim(),
                    Ports = txtPorts.Text.Trim(),
                    ResolveHostname = chkResolveHostname.Checked,
                    ResolveMac = chkResolveMac.Checked,
                    ScanPorts = chkScanPorts.Checked,
                    Threads = (int)numThreads.Value,
                    Timeout = (int)numTimeout.Value
                };

                _favoritesService.Add(fav);
                lblStatus.Text = $"Added favorite: {fav.Name}";
            }
        }

        // Export handlers
        private void MenuExportCsv_Click(object? sender, EventArgs e)
        {
            ExportResults(_csvExporter.Export, "CSV files (*.csv)|*.csv|All files (*.*)|*.*", ".csv");
        }

        private void MenuExportTxt_Click(object? sender, EventArgs e)
        {
            ExportResults(_txtExporter.Export, "Text files (*.txt)|*.txt|All files (*.*)|*.*", ".txt");
        }

        private void MenuExportXml_Click(object? sender, EventArgs e)
        {
            ExportResults(_xmlExporter.Export, "XML files (*.xml)|*.xml|All files (*.*)|*.*", ".xml");
        }

        private void MenuExportJson_Click(object? sender, EventArgs e)
        {
            ExportResults(_jsonExporter.Export, "JSON files (*.json)|*.json|All files (*.*)|*.*", ".json");
        }

        private void MenuExportHtml_Click(object? sender, EventArgs e)
        {
            if (_scanResults.Count == 0)
            {
                MessageBox.Show("No results to export. Run a scan first.", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "HTML files (*.html)|*.html|All files (*.*)|*.*",
                DefaultExt = ".html",
                FileName = $"PSI_IP_Report_{DateTime.Now:yyyyMMdd_HHmmss}.html"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var exporter = new HtmlExporter();
                    exporter.Export(dialog.FileName, _scanResults, _scanStartTime, DateTime.Now - _scanStartTime);
                    lblStatus.Text = $"HTML report exported to {Path.GetFileName(dialog.FileName)}";

                    if (MessageBox.Show("Report exported! Open in browser?", "Open Report",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo { FileName = dialog.FileName, UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Export error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void MenuExportSelection_Click(object? sender, EventArgs e)
        {
            var selectedHosts = GetSelectedHosts();
            if (selectedHosts.Count == 0)
            {
                MessageBox.Show("No hosts selected. Select hosts in the list first.", "Export Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|Text files (*.txt)|*.txt|XML files (*.xml)|*.xml",
                DefaultExt = ".csv",
                FileName = $"PSI_IP_Selection_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var ext = Path.GetExtension(dialog.FileName).ToLower();
                    switch (ext)
                    {
                        case ".csv":
                            _csvExporter.Export(dialog.FileName, selectedHosts);
                            break;
                        case ".txt":
                            _txtExporter.Export(dialog.FileName, selectedHosts);
                            break;
                        case ".xml":
                            _xmlExporter.Export(dialog.FileName, selectedHosts);
                            break;
                    }
                    lblStatus.Text = $"Selection exported to {Path.GetFileName(dialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Export error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private List<HostInfo> GetSelectedHosts()
        {
            var hosts = new List<HostInfo>();
            foreach (ListViewItem item in listViewResults.SelectedItems)
            {
                if (item.Tag is HostInfo host)
                    hosts.Add(host);
            }
            return hosts;
        }

        private void ExportResults(Action<string, List<HostInfo>> exportFunc, string filter, string defaultExt)
        {
            if (_scanResults.Count == 0)
            {
                MessageBox.Show("No results to export. Run a scan first.", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = filter,
                DefaultExt = defaultExt,
                FileName = $"PSI_IP_Scan_{DateTime.Now:yyyyMMdd_HHmmss}{defaultExt}"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    exportFunc(dialog.FileName, _scanResults);
                    lblStatus.Text = $"Results exported to {Path.GetFileName(dialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Export error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Selection handlers
        private void MenuSelectAlive_Click(object? sender, EventArgs e)
        {
            SelectHosts(h => h.IsAlive);
        }

        private void MenuSelectDead_Click(object? sender, EventArgs e)
        {
            SelectHosts(h => !h.IsAlive);
        }

        private void MenuSelectWithPorts_Click(object? sender, EventArgs e)
        {
            SelectHosts(h => h.OpenPorts != null && h.OpenPorts.Count > 0);
        }

        private void MenuSelectWithoutPorts_Click(object? sender, EventArgs e)
        {
            SelectHosts(h => h.OpenPorts == null || h.OpenPorts.Count == 0);
        }

        private void MenuSelectInvert_Click(object? sender, EventArgs e)
        {
            listViewResults.BeginUpdate();
            for (int i = 0; i < listViewResults.Items.Count; i++)
            {
                listViewResults.Items[i].Selected = !listViewResults.Items[i].Selected;
            }
            listViewResults.EndUpdate();
        }

        private void SelectHosts(Func<HostInfo, bool> predicate)
        {
            listViewResults.BeginUpdate();
            for (int i = 0; i < listViewResults.Items.Count; i++)
            {
                if (listViewResults.Items[i].Tag is HostInfo host)
                {
                    listViewResults.Items[i].Selected = predicate(host);
                }
            }
            listViewResults.EndUpdate();
            lblStatus.Text = $" {listViewResults.SelectedItems.Count} host(s) selected";
        }

        // Scan actions
        private void MenuRescanSelected_Click(object? sender, EventArgs e)
        {
            var selectedHosts = GetSelectedHosts();
            if (selectedHosts.Count == 0)
            {
                MessageBox.Show("No hosts selected.", "Rescan",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // TODO: Implement rescan of selected IPs
            MessageBox.Show($"Rescan of {selectedHosts.Count} host(s) is not yet implemented.", "Coming Soon",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MenuDeleteSelected_Click(object? sender, EventArgs e)
        {
            if (listViewResults.SelectedItems.Count == 0) return;

            var result = MessageBox.Show(
                $"Delete {listViewResults.SelectedItems.Count} selected host(s) from results?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                listViewResults.BeginUpdate();
                foreach (ListViewItem item in listViewResults.SelectedItems)
                {
                    if (item.Tag is HostInfo host)
                        _scanResults.Remove(host);
                    item.Remove();
                }
                listViewResults.EndUpdate();
                lblStatus.Text = $" {listViewResults.Items.Count} hosts remaining";
            }
        }

        private void MenuCopyIp_Click(object? sender, EventArgs e)
        {
            CopySelectedIps();
        }

        private void CopySelectedIps()
        {
            if (listViewResults.SelectedItems.Count == 0) return;

            var ips = new List<string>();
            foreach (ListViewItem item in listViewResults.SelectedItems)
            {
                if (item.Tag is HostInfo host)
                    ips.Add(host.IpAddress);
            }

            Clipboard.SetText(string.Join(Environment.NewLine, ips));
            lblStatus.Text = $" Copied {ips.Count} IP(s) to clipboard";
        }

        // Preferences
        private void MenuPreferences_Click(object? sender, EventArgs e)
        {
            using var form = new PreferencesForm(_preferencesService.Get());
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _preferencesService.Save(form.Result);
                ApplyPreferences(form.Result);
                lblStatus.Text = "Preferences saved";
            }
        }

        // Profiles (replace Favorites)
        private void MenuProfiles_Click(object? sender, EventArgs e)
        {
            using var form = new ProfilesForm(_profilesService.GetAll());
            var result = form.ShowDialog(this);

            if (result == DialogResult.OK && form.SelectedProfile != null)
            {
                LoadProfile(form.SelectedProfile);
            }
            else if (result == DialogResult.Yes && form.Tag is string name)
            {
                SaveCurrentAsProfile(name);
            }
        }

        private void LoadProfile(ScanProfile p)
        {
            txtStartIp.Text = p.StartIp;
            txtEndIp.Text = p.EndIp;
            txtPorts.Text = p.Ports;
            chkResolveHostname.Checked = p.ResolveHostname;
            chkResolveMac.Checked = p.ResolveMac;
            chkScanPorts.Checked = p.ScanPorts;
            numThreads.Value = Math.Min(Math.Max(p.Threads, (int)numThreads.Minimum), (int)numThreads.Maximum);
            numTimeout.Value = Math.Min(Math.Max(p.Timeout, (int)numTimeout.Minimum), (int)numTimeout.Maximum);
            lblStatus.Text = $"Loaded profile: {p.Name}";
        }

        private void SaveCurrentAsProfile(string name)
        {
            var prefs = _preferencesService.Get();
            var profile = new ScanProfile
            {
                Name = name,
                StartIp = txtStartIp.Text.Trim(),
                EndIp = txtEndIp.Text.Trim(),
                Ports = txtPorts.Text.Trim(),
                ResolveHostname = chkResolveHostname.Checked,
                ResolveMac = chkResolveMac.Checked,
                ScanPorts = chkScanPorts.Checked,
                Threads = (int)numThreads.Value,
                Timeout = (int)numTimeout.Value,
                ThreadDelay = prefs.ThreadDelay,
                PingCount = prefs.PingCount,
                PortTimeout = prefs.PortTimeout,
                AdaptPortTimeout = prefs.AdaptPortTimeout,
                MinPortTimeout = prefs.MinPortTimeout,
                ScanDeadHosts = prefs.ScanDeadHosts,
                DnsTimeout = prefs.DnsTimeout,
                DisplayFilter = prefs.DisplayFilter.ToString()
            };

            _profilesService.Add(profile);
            lblStatus.Text = $"Saved profile: {name}";
        }

        // Scan History
        private void MenuHistory_Click(object? sender, EventArgs e)
        {
            var history = _historyService.GetAll();
            if (history.Count == 0)
            {
                MessageBox.Show("No scan history available.", "History", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new Form
            {
                Text = "Recent Scans",
                Size = new Size(520, 380),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var listView = new ListView
            {
                Location = new Point(12, 12),
                Size = new Size(480, 240),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            listView.Columns.Add("Date", 130);
            listView.Columns.Add("IP Range", 140);
            listView.Columns.Add("Alive", 60);
            listView.Columns.Add("Total", 60);
            listView.Columns.Add("Duration", 60);

            foreach (var h in history)
            {
                var item = new ListViewItem(h.ScanDate.ToString("yyyy-MM-dd HH:mm"));
                item.SubItems.Add($"{h.StartIp} - {h.EndIp}");
                item.SubItems.Add(h.AliveHosts.ToString());
                item.SubItems.Add(h.TotalHosts.ToString());
                item.SubItems.Add(h.Duration);
                item.Tag = h;
                listView.Items.Add(item);
            }

            var btnView = new Button
            {
                Text = "View Results",
                Location = new Point(12, 265),
                Size = new Size(100, 28),
                Enabled = false
            };
            btnView.Click += (s, ev) =>
            {
                if (listView.SelectedItems.Count > 0 && listView.SelectedItems[0].Tag is ScanHistoryEntry entry)
                {
                    // Load results into main ListView
                    _scanResults.Clear();
                    _scanResults.AddRange(entry.Results);
                    listViewResults.BeginUpdate();
                    listViewResults.Items.Clear();
                    txtSearch.Clear();
                    foreach (var host in entry.Results)
                    {
                        AddHostToListView(host);
                    }
                    listViewResults.EndUpdate();
                    txtStartIp.Text = entry.StartIp;
                    txtEndIp.Text = entry.EndIp;
                    if (!string.IsNullOrWhiteSpace(entry.Ports))
                        txtPorts.Text = entry.Ports;
                    progressBar.Value = 100;
                    lblAlive.Text = $" ● Alive: {entry.AliveHosts} ";
                    lblDead.Text = $" ● Dead: {entry.TotalHosts - entry.AliveHosts} ";
                    lblTotal.Text = $" Total: {entry.TotalHosts} ";
                    lblTime.Text = $" Duration: {entry.Duration} ";
                    lblStatus.Text = $"Loaded scan from {entry.ScanDate:yyyy-MM-dd HH:mm} ({entry.AliveHosts} alive)";
                    form.Close();
                }
            };

            var btnClear = new Button
            {
                Text = "Clear History",
                Location = new Point(122, 265),
                Size = new Size(100, 28)
            };
            btnClear.Click += (s, ev) =>
            {
                _historyService.Clear();
                listView.Items.Clear();
            };

            var btnClose = new Button
            {
                Text = "Close",
                Location = new Point(392, 265),
                Size = new Size(100, 28),
                DialogResult = DialogResult.Cancel
            };

            listView.SelectedIndexChanged += (s, ev) => btnView.Enabled = listView.SelectedItems.Count > 0;
            listView.DoubleClick += (s, ev) => btnView.PerformClick();

            form.Controls.AddRange(new Control[] { listView, btnView, btnClear, btnClose });
            form.CancelButton = btnClose;
            form.ShowDialog(this);
        }

        // Quick Copy IP:Ports
        private void MenuCopyIpPorts_Click(object? sender, EventArgs e)
        {
            CopySelectedIpsWithPorts();
        }

        private void CopySelectedIpsWithPorts()
        {
            if (listViewResults.SelectedItems.Count == 0) return;

            var entries = new List<string>();
            foreach (ListViewItem item in listViewResults.SelectedItems)
            {
                if (item.Tag is HostInfo host && host.OpenPorts.Count > 0)
                {
                    entries.Add($"{host.IpAddress}:{string.Join(",", host.OpenPorts.OrderBy(p => p))}");
                }
                else if (item.Tag is HostInfo h)
                {
                    entries.Add(h.IpAddress);
                }
            }

            Clipboard.SetText(string.Join(Environment.NewLine, entries));
            lblStatus.Text = $" Copied {entries.Count} IP:Port(s) to clipboard";
        }

        // Wake-on-LAN
        private void MenuWakeOnLan_Click(object? sender, EventArgs e)
        {
            if (listViewResults.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select a host to send Wake-on-LAN packet.", "WoL",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var host = listViewResults.SelectedItems[0].Tag as HostInfo;
            if (host == null) return;

            if (string.IsNullOrEmpty(host.MacAddress))
            {
                MessageBox.Show($"No MAC address available for {host.IpAddress}.\nMake sure 'Resolve MAC' is enabled.", "WoL",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Send Wake-on-LAN magic packet to:\n{host.IpAddress} ({host.MacAddress})?",
                "Confirm Wake-on-LAN",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (WakeOnLan.SendWakePacket(host.MacAddress))
                {
                    lblStatus.Text = $" WoL packet sent to {host.IpAddress} ({host.MacAddress})";
                    MessageBox.Show($"Magic packet sent to {host.MacAddress}\nThe host should wake up within a few seconds.", "WoL Sent",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to send WoL packet.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ApplyPreferences(AppPreferences prefs)
        {
            numThreads.Value = Math.Min(Math.Max(prefs.MaxThreads, (int)numThreads.Minimum), (int)numThreads.Maximum);
            numTimeout.Value = Math.Min(Math.Max(prefs.PingTimeout, (int)numTimeout.Minimum), (int)numTimeout.Maximum);
            chkResolveHostname.Checked = prefs.ResolveHostname;
            chkResolveMac.Checked = prefs.ResolveMac;
            chkScanPorts.Checked = prefs.ScanPorts;

            if (!string.IsNullOrWhiteSpace(prefs.PortSelection))
                txtPorts.Text = prefs.PortSelection;

            listViewResults.GridLines = prefs.ShowGridLines;
            listViewResults.FullRowSelect = prefs.FullRowSelect;

            _displayFilter = prefs.DisplayFilter;
        }

        // Fetchers
        private void MenuFetchers_Click(object? sender, EventArgs e)
        {
            using var form = new FetchersForm(_fetchersService);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                // Columns are now updated - for a real implementation,
                // you would rebuild the ListView columns here
                lblStatus.Text = "Fetcher columns updated";
            }
        }

        // Scan Statistics
        private void MenuScanStats_Click(object? sender, EventArgs e)
        {
            if (_scanResults.Count == 0)
            {
                MessageBox.Show("No scan results available. Run a scan first.", "Statistics",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var stats = CalculateStats();
            using var form = new StatsForm(stats);
            form.ShowDialog(this);
        }

        // Subnet Calculator
        private void MenuSubnetCalc_Click(object? sender, EventArgs e)
        {
            using var form = new SubnetCalculatorForm();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                txtStartIp.Text = form.StartIp;
                txtEndIp.Text = form.EndIp;
                lblStatus.Text = LocalizationHelper.Get("Status.LoadedProfile", form.StartIp, form.EndIp);
            }
        }

        private void MenuLangEnglish_Click(object? sender, EventArgs e)
        {
            SwitchLanguage("en-US");
        }

        private void MenuLangFrench_Click(object? sender, EventArgs e)
        {
            SwitchLanguage("fr-FR");
        }

        private void MenuLangGerman_Click(object? sender, EventArgs e) => SwitchLanguage("de-DE");
        private void MenuLangSpanish_Click(object? sender, EventArgs e) => SwitchLanguage("es-ES");
        private void MenuLangItalian_Click(object? sender, EventArgs e) => SwitchLanguage("it-IT");
        private void MenuLangPortuguese_Click(object? sender, EventArgs e) => SwitchLanguage("pt-BR");
        private void MenuLangDutch_Click(object? sender, EventArgs e) => SwitchLanguage("nl-NL");
        private void MenuLangRussian_Click(object? sender, EventArgs e) => SwitchLanguage("ru-RU");
        private void MenuLangChinese_Click(object? sender, EventArgs e) => SwitchLanguage("zh-CN");
        private void MenuLangJapanese_Click(object? sender, EventArgs e) => SwitchLanguage("ja-JP");

        private void SwitchLanguage(string cultureCode)
        {
            var prefs = _preferencesService.Get();
            prefs.Language = cultureCode;
            _preferencesService.Save(prefs);
            Application.Restart();
        }

        private ScanStats CalculateStats()
        {
            var aliveHosts = _scanResults.Where(h => h.IsAlive).ToList();
            var pingTimes = aliveHosts.Where(h => h.PingTime > 0).Select(h => h.PingTime).ToList();

            return new ScanStats
            {
                TotalScanned = _scanResults.Count,
                AliveHosts = aliveHosts.Count,
                DeadHosts = _scanResults.Count - aliveHosts.Count,
                HostsWithOpenPorts = _scanResults.Count(h => h.OpenPorts != null && h.OpenPorts.Count > 0),
                TotalOpenPorts = _scanResults.Sum(h => h.OpenPorts?.Count ?? 0),
                AvgPingTime = pingTimes.Count > 0 ? pingTimes.Average() : 0,
                MinPingTime = pingTimes.Count > 0 ? pingTimes.Min() : 0,
                MaxPingTime = pingTimes.Count > 0 ? pingTimes.Max() : 0,
                Duration = DateTime.Now - _scanStartTime,
                StartTime = _scanStartTime,
                EndTime = DateTime.Now
            };
        }

        // Context menu handlers
        private void CtxCopyIp_Click(object? sender, EventArgs e)
        {
            CopySelectedIps();
        }

        private void CtxCopyAll_Click(object? sender, EventArgs e)
        {
            if (listViewResults.SelectedItems.Count == 0) return;

            var lines = new List<string>();
            foreach (ListViewItem item in listViewResults.SelectedItems)
            {
                if (item.Tag is HostInfo host)
                {
                    var line = $"IP: {host.IpAddress} | Status: {(host.IsAlive ? "Alive" : "Dead")}";
                    if (host.IsAlive) line += $" | Ping: {host.PingTime} ms";
                    if (!string.IsNullOrEmpty(host.Hostname)) line += $" | Hostname: {host.Hostname}";
                    if (!string.IsNullOrEmpty(host.MacAddress)) line += $" | MAC: {host.MacAddress}";
                    if (!string.IsNullOrEmpty(host.MacVendor)) line += $" | Vendor: {host.MacVendor}";
                    if (host.OpenPorts.Count > 0) line += $" | Ports: {host.OpenPortsString}";
                    lines.Add(line);
                }
            }

            Clipboard.SetText(string.Join(Environment.NewLine, lines));
            lblStatus.Text = $" Copied {lines.Count} host(s) info to clipboard";
        }

        private void CtxOpenHttp_Click(object? sender, EventArgs e)
        {
            if (listViewResults.SelectedItems.Count > 0)
            {
                var host = listViewResults.SelectedItems[0].Tag as HostInfo;
                if (host != null && host.IsAlive)
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = $"http://{host.IpAddress}",
                            UseShellExecute = true
                        });
                    }
                    catch
                    {
                        // Browser not available
                    }
                }
            }
        }

        private void ListViewResults_DoubleClick(object? sender, EventArgs e)
        {
            if (listViewResults.SelectedItems.Count > 0)
            {
                var host = listViewResults.SelectedItems[0].Tag as HostInfo;
                if (host != null && host.IsAlive)
                {
                    var portsForm = new PortsForm(host);
                    portsForm.ShowDialog(this);
                }
            }
        }

        private SortOrder _sortOrder = SortOrder.Ascending;
        private int _sortColumn = -1;

        private void ListViewResults_ColumnClick(object? sender, ColumnClickEventArgs e)
        {
            if (e.Column == _sortColumn)
                _sortOrder = _sortOrder == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
            else
            {
                _sortColumn = e.Column;
                _sortOrder = SortOrder.Ascending;
            }

            listViewResults.BeginUpdate();
            listViewResults.ListViewItemSorter = new ListViewItemComparer(e.Column, _sortOrder);
            listViewResults.Sort();
            listViewResults.EndUpdate();
        }

        private class ListViewItemComparer : System.Collections.IComparer
        {
            private readonly int _column;
            private readonly SortOrder _order;

            public ListViewItemComparer(int column, SortOrder order)
            {
                _column = column;
                _order = order;
            }

            public int Compare(object? x, object? y)
            {
                if (x is not ListViewItem a || y is not ListViewItem b) return 0;

                int result = 0;

                if (_column == 1) // IP Address - sort numerically
                {
                    uint ipA = 0, ipB = 0;
                    if (a.Tag is HostInfo hA && System.Net.IPAddress.TryParse(hA.IpAddress, out var addrA))
                        ipA = IpToUInt32(addrA.GetAddressBytes());
                    if (b.Tag is HostInfo hB && System.Net.IPAddress.TryParse(hB.IpAddress, out var addrB))
                        ipB = IpToUInt32(addrB.GetAddressBytes());
                    result = ipA.CompareTo(ipB);
                }
                else if (_column == 2) // Ping - sort numerically
                {
                    long pingA = 0, pingB = 0;
                    if (a.Tag is HostInfo hA) pingA = hA.PingTime;
                    if (b.Tag is HostInfo hB) pingB = hB.PingTime;
                    result = pingA.CompareTo(pingB);
                }
                else if (_column == 0) // Status
                {
                    bool aliveA = a.Tag is HostInfo ha && ha.IsAlive;
                    bool aliveB = b.Tag is HostInfo hb && hb.IsAlive;
                    result = aliveA.CompareTo(aliveB);
                }
                else // Text columns: Hostname, MAC, Vendor, Ports
                {
                    string textA = a.SubItems.Count > _column ? a.SubItems[_column].Text : "";
                    string textB = b.SubItems.Count > _column ? b.SubItems[_column].Text : "";
                    result = string.Compare(textA, textB, StringComparison.OrdinalIgnoreCase);
                }

                return _order == SortOrder.Descending ? -result : result;
            }
        }
    }
}
