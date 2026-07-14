using PSI_IP_Scanner.Services;

namespace PSI_IP_Scanner
{
    public class PreferencesForm : Form
    {
        private readonly AppPreferences _prefs;
        private TabControl tabControl;
        private TabPage tabScanning;
        private TabPage tabPorts;
        private TabPage tabDisplay;
        private Button btnOK;
        private Button btnCancel;
        private Button btnDefault;

        // Scanning tab
        private NumericUpDown numMaxThreads;
        private NumericUpDown numThreadDelay;
        private NumericUpDown numPingTimeout;
        private NumericUpDown numPingCount;
        private CheckBox chkResolveHostname;
        private NumericUpDown numDnsTimeout;
        private CheckBox chkResolveMac;
        private CheckBox chkScanPorts;
        private CheckBox chkScanDeadHosts;

        // Ports tab
        private TextBox txtPortSelection;
        private NumericUpDown numPortTimeout;
        private CheckBox chkAdaptPortTimeout;
        private NumericUpDown numMinPortTimeout;
        private Dictionary<string, CheckBox> _presetCheckboxes = new();

        // Display tab
        private ComboBox cmbDisplayFilter;
        private CheckBox chkShowGridLines;
        private CheckBox chkFullRowSelect;
        private CheckBox chkAskConfirmation;

        public AppPreferences Result { get; private set; }

        public PreferencesForm(AppPreferences prefs)
        {
            _prefs = prefs;
            Result = prefs;
            InitializeUI();
            Program.SetAppIcon(this);
            LoadValues();
        }

        private void InitializeUI()
        {
            this.Text = LocalizationHelper.Get("Prefs.Title");
            this.ClientSize = new Size(460, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            tabControl = new TabControl
            {
                Location = new Point(12, 12),
                Size = new Size(436, 390)
            };

            tabScanning = new TabPage(LocalizationHelper.Get("Prefs.TabScanning"));
            InitializeScanningTab();

            tabPorts = new TabPage(LocalizationHelper.Get("Prefs.TabPorts"));
            InitializePortsTab();

            tabDisplay = new TabPage(LocalizationHelper.Get("Prefs.TabDisplay"));
            InitializeDisplayTab();

            tabControl.TabPages.AddRange(new[] { tabScanning, tabPorts, tabDisplay });

            btnDefault = new Button
            {
                Text = LocalizationHelper.Get("Prefs.btnDefault"),
                Location = new Point(12, 415),
                Size = new Size(110, 28)
            };
            btnDefault.Click += (s, e) => ResetDefaults();

            btnOK = new Button
            {
                Text = LocalizationHelper.Get("Prefs.btnOK"),
                Location = new Point(278, 415),
                Size = new Size(80, 28),
                DialogResult = DialogResult.OK
            };
            btnOK.Click += (s, e) => SaveValues();

            btnCancel = new Button
            {
                Text = LocalizationHelper.Get("Prefs.btnCancel"),
                Location = new Point(368, 415),
                Size = new Size(80, 28),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.AddRange(new Control[] { tabControl, btnDefault, btnOK, btnCancel });
            this.CancelButton = btnCancel;
        }

        private void InitializeScanningTab()
        {
            tabScanning.Padding = new Padding(12);

            var lblThreads = new Label { Text = LocalizationHelper.Get("Prefs.lblThreads"), Location = new Point(12, 15), AutoSize = true };
            numMaxThreads = new NumericUpDown
            {
                Location = new Point(170, 12),
                Size = new Size(80, 23),
                Minimum = 1,
                Maximum = 500,
                Value = 200
            };

            var lblDelay = new Label { Text = LocalizationHelper.Get("Prefs.lblThreadDelay"), Location = new Point(12, 45), AutoSize = true };
            numThreadDelay = new NumericUpDown
            {
                Location = new Point(170, 42),
                Size = new Size(80, 23),
                Minimum = 0,
                Maximum = 5000,
                Value = 5,
                Increment = 5
            };

            var lblPingTimeout = new Label { Text = LocalizationHelper.Get("Prefs.lblPingTimeout"), Location = new Point(12, 75), AutoSize = true };
            numPingTimeout = new NumericUpDown
            {
                Location = new Point(170, 72),
                Size = new Size(80, 23),
                Minimum = 100,
                Maximum = 10000,
                Value = 1000,
                Increment = 100
            };

            var lblPingCount = new Label { Text = LocalizationHelper.Get("Prefs.lblPingCount"), Location = new Point(12, 105), AutoSize = true };
            numPingCount = new NumericUpDown
            {
                Location = new Point(170, 102),
                Size = new Size(80, 23),
                Minimum = 1,
                Maximum = 20,
                Value = 3
            };

            chkResolveHostname = new CheckBox
            {
                Text = LocalizationHelper.Get("Prefs.chkResolveHostname"),
                Location = new Point(12, 138),
                AutoSize = true,
                Checked = true
            };

            var lblDnsTimeout = new Label { Text = LocalizationHelper.Get("Prefs.lblDnsTimeout"), Location = new Point(30, 164), AutoSize = true };
            numDnsTimeout = new NumericUpDown
            {
                Location = new Point(170, 161),
                Size = new Size(80, 23),
                Minimum = 500,
                Maximum = 15000,
                Value = 1000,
                Increment = 500
            };

            chkResolveMac = new CheckBox
            {
                Text = LocalizationHelper.Get("Prefs.chkResolveMac"),
                Location = new Point(12, 190),
                AutoSize = true,
                Checked = true
            };

            chkScanPorts = new CheckBox
            {
                Text = LocalizationHelper.Get("Prefs.chkScanPorts"),
                Location = new Point(12, 216),
                AutoSize = true,
                Checked = true
            };

            chkScanDeadHosts = new CheckBox
            {
                Text = LocalizationHelper.Get("Prefs.chkScanDeadHosts"),
                Location = new Point(12, 242),
                AutoSize = true,
                Checked = false
            };

            tabScanning.Controls.AddRange(new Control[] {
                lblThreads, numMaxThreads,
                lblDelay, numThreadDelay,
                lblPingTimeout, numPingTimeout,
                lblPingCount, numPingCount,
                chkResolveHostname, lblDnsTimeout, numDnsTimeout, chkResolveMac, chkScanPorts, chkScanDeadHosts
            });
        }

        private void InitializePortsTab()
        {
            tabPorts.Padding = new Padding(12);

            var lblInfo = new Label
            {
                Text = LocalizationHelper.Get("Prefs.lblPortSelection"),
                Location = new Point(12, 18),
                AutoSize = true
            };

            txtPortSelection = new TextBox
            {
                Location = new Point(12, 42),
                Size = new Size(400, 50),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9F),
                Text = "21, 22, 23, 25, 53, 80, 110, 139, 443, 445, 3389, 8080"
            };

            var lblPresets = new Label
            {
                Text = LocalizationHelper.Get("Prefs.lblPresets"),
                Location = new Point(12, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };

            var presets = ServiceDetection.GetPresets();
            int y = 122;
            int col = 0;
            foreach (var preset in presets)
            {
                var chk = new CheckBox
                {
                    Text = preset.Key,
                    Location = new Point(12 + col * 140, y),
                    AutoSize = true,
                    Tag = preset.Value
                };
                chk.CheckedChanged += (s, e) => ApplyPreset(chk);
                _presetCheckboxes[preset.Key] = chk;
                tabPorts.Controls.Add(chk);

                col++;
                if (col >= 3) { col = 0; y += 24; }
            }

            var lblTimeout = new Label { Text = LocalizationHelper.Get("Prefs.lblPortTimeout"), Location = new Point(12, y + 35), AutoSize = true };
            numPortTimeout = new NumericUpDown
            {
                Location = new Point(170, y + 32),
                Size = new Size(80, 23),
                Minimum = 100,
                Maximum = 10000,
                Value = 1500,
                Increment = 100
            };

            chkAdaptPortTimeout = new CheckBox
            {
                Text = LocalizationHelper.Get("Prefs.chkAdaptPortTimeout"),
                Location = new Point(12, y + 65),
                AutoSize = true,
                Checked = true
            };

            var lblMinTimeout = new Label { Text = LocalizationHelper.Get("Prefs.lblMinPortTimeout"), Location = new Point(12, y + 95), AutoSize = true };
            numMinPortTimeout = new NumericUpDown
            {
                Location = new Point(170, y + 92),
                Size = new Size(80, 23),
                Minimum = 10,
                Maximum = 5000,
                Value = 100,
                Increment = 10
            };
            numMinPortTimeout.Enabled = chkAdaptPortTimeout.Checked;
            chkAdaptPortTimeout.CheckedChanged += (s, e) => numMinPortTimeout.Enabled = chkAdaptPortTimeout.Checked;

            tabPorts.Controls.AddRange(new Control[] { lblInfo, txtPortSelection, lblPresets, lblTimeout, numPortTimeout, chkAdaptPortTimeout, lblMinTimeout, numMinPortTimeout });
        }

        private void ApplyPreset(CheckBox chk)
        {
            if (chk.Tag is not int[] ports) return;

            var currentPorts = ParsePortString(txtPortSelection.Text);
            var portSet = new HashSet<int>(currentPorts);

            if (chk.Checked)
            {
                foreach (var p in ports) portSet.Add(p);
            }
            else
            {
                foreach (var p in ports) portSet.Remove(p);
            }

            txtPortSelection.Text = string.Join(", ", portSet.OrderBy(p => p));
        }

        private List<int> ParsePortString(string text)
        {
            var ports = new List<int>();
            var parts = text.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                if (int.TryParse(part.Trim(), out int port) && port > 0 && port <= 65535)
                    ports.Add(port);
            }
            return ports;
        }

        private void InitializeDisplayTab()
        {
            tabDisplay.Padding = new Padding(12);

            var lblFilter = new Label { Text = LocalizationHelper.Get("Prefs.lblDisplayFilter"), Location = new Point(12, 18), AutoSize = true };
            cmbDisplayFilter = new ComboBox
            {
                Location = new Point(12, 42),
                Size = new Size(200, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDisplayFilter.Items.AddRange(new object[] {
                LocalizationHelper.Get("Prefs.FilterAll"),
                LocalizationHelper.Get("Prefs.FilterAlive"),
                LocalizationHelper.Get("Prefs.FilterDead")
            });
            cmbDisplayFilter.SelectedIndex = 0;

            chkShowGridLines = new CheckBox
            {
                Text = LocalizationHelper.Get("Prefs.chkShowGridLines"),
                Location = new Point(12, 80),
                AutoSize = true,
                Checked = true
            };

            chkFullRowSelect = new CheckBox
            {
                Text = LocalizationHelper.Get("Prefs.chkFullRowSelect"),
                Location = new Point(12, 108),
                AutoSize = true,
                Checked = true
            };

            chkAskConfirmation = new CheckBox
            {
                Text = LocalizationHelper.Get("Prefs.chkAskConfirm"),
                Location = new Point(12, 140),
                AutoSize = true,
                Checked = true
            };

            tabDisplay.Controls.AddRange(new Control[] { lblFilter, cmbDisplayFilter, chkShowGridLines, chkFullRowSelect, chkAskConfirmation });
        }

        private void LoadValues()
        {
            numMaxThreads.Value = _prefs.MaxThreads;
            numThreadDelay.Value = _prefs.ThreadDelay;
            numPingTimeout.Value = _prefs.PingTimeout;
            numPingCount.Value = _prefs.PingCount;
            chkResolveHostname.Checked = _prefs.ResolveHostname;
            numDnsTimeout.Value = _prefs.DnsTimeout;
            chkResolveMac.Checked = _prefs.ResolveMac;
            chkScanPorts.Checked = _prefs.ScanPorts;
            chkScanDeadHosts.Checked = _prefs.ScanDeadHosts;

            txtPortSelection.Text = _prefs.PortSelection;
            numPortTimeout.Value = _prefs.PortTimeout;
            chkAdaptPortTimeout.Checked = _prefs.AdaptPortTimeout;
            numMinPortTimeout.Value = _prefs.MinPortTimeout;

            // Detect which presets match the current port selection
            var currentPorts = ParsePortString(txtPortSelection.Text);
            var portSet = new HashSet<int>(currentPorts);
            foreach (var kvp in _presetCheckboxes)
            {
                if (kvp.Value.Tag is int[] presetPorts)
                {
                    kvp.Value.Checked = presetPorts.All(p => portSet.Contains(p));
                }
            }

            cmbDisplayFilter.SelectedIndex = _prefs.DisplayFilter switch
            {
                DisplayFilter.AliveHostsOnly => 1,
                DisplayFilter.DeadHostsOnly => 2,
                _ => 0
            };
            chkShowGridLines.Checked = _prefs.ShowGridLines;
            chkFullRowSelect.Checked = _prefs.FullRowSelect;
            chkAskConfirmation.Checked = _prefs.AskScanConfirmation;
        }

        private void SaveValues()
        {
            Result = new AppPreferences
            {
                MaxThreads = (int)numMaxThreads.Value,
                ThreadDelay = (int)numThreadDelay.Value,
                PingTimeout = (int)numPingTimeout.Value,
                PingCount = (int)numPingCount.Value,
                ResolveHostname = chkResolveHostname.Checked,
                DnsTimeout = (int)numDnsTimeout.Value,
                ResolveMac = chkResolveMac.Checked,
                ScanPorts = chkScanPorts.Checked,
                ScanDeadHosts = chkScanDeadHosts.Checked,

                PortSelection = txtPortSelection.Text.Trim(),
                PortTimeout = (int)numPortTimeout.Value,
                AdaptPortTimeout = chkAdaptPortTimeout.Checked,
                MinPortTimeout = (int)numMinPortTimeout.Value,

                DisplayFilter = cmbDisplayFilter.SelectedIndex switch
                {
                    1 => DisplayFilter.AliveHostsOnly,
                    2 => DisplayFilter.DeadHostsOnly,
                    _ => DisplayFilter.AllHosts
                },
                ShowGridLines = chkShowGridLines.Checked,
                FullRowSelect = chkFullRowSelect.Checked,
                AskScanConfirmation = chkAskConfirmation.Checked
            };
        }

        private void ResetDefaults()
        {
            var d = new AppPreferences();
            numMaxThreads.Value = d.MaxThreads;
            numThreadDelay.Value = d.ThreadDelay;
            numPingTimeout.Value = d.PingTimeout;
            numPingCount.Value = d.PingCount;
            chkResolveHostname.Checked = d.ResolveHostname;
            numDnsTimeout.Value = d.DnsTimeout;
            chkResolveMac.Checked = d.ResolveMac;
            chkScanPorts.Checked = d.ScanPorts;
            chkScanDeadHosts.Checked = d.ScanDeadHosts;
            txtPortSelection.Text = d.PortSelection;
            numPortTimeout.Value = d.PortTimeout;
            chkAdaptPortTimeout.Checked = d.AdaptPortTimeout;
            numMinPortTimeout.Value = d.MinPortTimeout;
            cmbDisplayFilter.SelectedIndex = 0;
            chkShowGridLines.Checked = d.ShowGridLines;
            chkFullRowSelect.Checked = d.FullRowSelect;
            chkAskConfirmation.Checked = d.AskScanConfirmation;
        }
    }
}
