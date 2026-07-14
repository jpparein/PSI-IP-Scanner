namespace PSI_IP_Scanner
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip = new MenuStrip();
            fileMenu = new ToolStripMenuItem();
            menuSelectPorts = new ToolStripMenuItem();
            menuSep1 = new ToolStripSeparator();
            menuFavorites = new ToolStripMenuItem();
            menuSep2 = new ToolStripSeparator();
            menuExportJson = new ToolStripMenuItem();
            menuExportHtml = new ToolStripMenuItem();
            menuSep3 = new ToolStripSeparator();
            menuExit = new ToolStripMenuItem();
            scanMenu = new ToolStripMenuItem();
            menuStartScan = new ToolStripMenuItem();
            menuStopScan = new ToolStripMenuItem();
            menuSep4 = new ToolStripSeparator();
            menuRescanSelected = new ToolStripMenuItem();
            menuDeleteSelected = new ToolStripMenuItem();
            menuCopyIp = new ToolStripMenuItem();
            menuCopyIpPorts = new ToolStripMenuItem();
            menuSepTools = new ToolStripSeparator();
            menuWakeOnLan = new ToolStripMenuItem();
            menuSepHistory = new ToolStripSeparator();
            menuHistory = new ToolStripMenuItem();
            toolsMenu = new ToolStripMenuItem();
            menuPreferences = new ToolStripMenuItem();
            menuFetchers = new ToolStripMenuItem();
            menuSep5 = new ToolStripSeparator();
            menuSelectAlive = new ToolStripMenuItem();
            menuSelectDead = new ToolStripMenuItem();
            menuSelectWithPorts = new ToolStripMenuItem();
            menuSelectWithoutPorts = new ToolStripMenuItem();
            menuSelectInvert = new ToolStripMenuItem();
            menuSep6 = new ToolStripSeparator();
            menuScanStats = new ToolStripMenuItem();
            menuSepCalc = new ToolStripSeparator();
            menuSubnetCalc = new ToolStripMenuItem();
            menuLanguage = new ToolStripMenuItem();
            menuLangEnglish = new ToolStripMenuItem();
            menuLangFrench = new ToolStripMenuItem();
            menuLangSep1 = new ToolStripSeparator();
            menuLangGerman = new ToolStripMenuItem();
            menuLangSpanish = new ToolStripMenuItem();
            menuLangItalian = new ToolStripMenuItem();
            menuLangPortuguese = new ToolStripMenuItem();
            menuLangDutch = new ToolStripMenuItem();
            menuLangRussian = new ToolStripMenuItem();
            menuLangChinese = new ToolStripMenuItem();
            menuLangJapanese = new ToolStripMenuItem();
            helpMenu = new ToolStripMenuItem();
            menuAbout = new ToolStripMenuItem();
            menuSep7 = new ToolStripSeparator();
            menuWebsite = new ToolStripMenuItem();
            menuFaq = new ToolStripMenuItem();
            menuReportIssue = new ToolStripMenuItem();
            menuExportCsv = new ToolStripMenuItem();
            menuExportTxt = new ToolStripMenuItem();
            menuExportXml = new ToolStripMenuItem();
            menuExportSelection = new ToolStripMenuItem();
            panelNetwork = new Panel();
            lblNetworkInfo = new Label();
            panelInput = new Panel();
            lblStartIp = new Label();
            txtStartIp = new TextBox();
            lblEndIp = new Label();
            txtEndIp = new TextBox();
            lblCidr = new Label();
            txtCidr = new TextBox();
            btnDetect = new Button();
            btnScan = new Button();
            btnStop = new Button();
            panelPorts = new Panel();
            lblPorts = new Label();
            txtPorts = new TextBox();
            panelOptions = new Panel();
            chkResolveHostname = new CheckBox();
            chkResolveMac = new CheckBox();
            chkScanPorts = new CheckBox();
            lblThreads = new Label();
            numThreads = new NumericUpDown();
            lblTimeout = new Label();
            numTimeout = new NumericUpDown();
            panelSearch = new Panel();
            txtSearch = new TextBox();
            lblSearch = new Label();
            listViewResults = new ListView();
            colStatus = new ColumnHeader();
            colIp = new ColumnHeader();
            colPing = new ColumnHeader();
            colHostname = new ColumnHeader();
            colMac = new ColumnHeader();
            colVendor = new ColumnHeader();
            colPorts = new ColumnHeader();
            contextMenu = new ContextMenuStrip(components);
            ctxCopyIp = new ToolStripMenuItem();
            ctxCopyAll = new ToolStripMenuItem();
            ctxRescan = new ToolStripMenuItem();
            ctxDelete = new ToolStripMenuItem();
            ctxSep1 = new ToolStripSeparator();
            ctxOpenHttp = new ToolStripMenuItem();
            ctxTelnet = new ToolStripMenuItem();
            imageListStatus = new ImageList(components);
            progressBar = new ProgressBar();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblAlive = new ToolStripStatusLabel();
            lblDead = new ToolStripStatusLabel();
            lblTotal = new ToolStripStatusLabel();
            lblTime = new ToolStripStatusLabel();
            imageListFlags = new ImageList(components);
            menuStrip.SuspendLayout();
            panelNetwork.SuspendLayout();
            panelInput.SuspendLayout();
            panelPorts.SuspendLayout();
            panelOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numThreads).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTimeout).BeginInit();
            panelSearch.SuspendLayout();
            contextMenu.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, scanMenu, toolsMenu, menuLanguage, helpMenu });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(950, 24);
            menuStrip.TabIndex = 9;
            // 
            // fileMenu
            // 
            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { menuSelectPorts, menuSep1, menuFavorites, menuSep2, menuExportJson, menuExportHtml, menuSep3, menuExit });
            fileMenu.Name = "fileMenu";
            fileMenu.Size = new Size(37, 20);
            fileMenu.Text = "&File";
            // 
            // menuSelectPorts
            // 
            menuSelectPorts.Name = "menuSelectPorts";
            menuSelectPorts.ShortcutKeys = Keys.Control | Keys.P;
            menuSelectPorts.Size = new Size(204, 22);
            menuSelectPorts.Text = "Select &Ports...";
            menuSelectPorts.Click += MenuSelectPorts_Click;
            // 
            // menuSep1
            // 
            menuSep1.Name = "menuSep1";
            menuSep1.Size = new Size(201, 6);
            // 
            // menuFavorites
            // 
            menuFavorites.Name = "menuFavorites";
            menuFavorites.ShortcutKeys = Keys.Control | Keys.D;
            menuFavorites.Size = new Size(204, 22);
            menuFavorites.Text = "&Profiles...";
            menuFavorites.Click += MenuProfiles_Click;
            // 
            // menuSep2
            // 
            menuSep2.Name = "menuSep2";
            menuSep2.Size = new Size(201, 6);
            // 
            // menuExportJson
            // 
            menuExportJson.Name = "menuExportJson";
            menuExportJson.Size = new Size(204, 22);
            menuExportJson.Text = "Export to JS&ON...";
            menuExportJson.Click += MenuExportJson_Click;
            // 
            // menuExportHtml
            // 
            menuExportHtml.Name = "menuExportHtml";
            menuExportHtml.Size = new Size(204, 22);
            menuExportHtml.Text = "Export to &HTML Report...";
            menuExportHtml.Click += MenuExportHtml_Click;
            // 
            // menuSep3
            // 
            menuSep3.Name = "menuSep3";
            menuSep3.Size = new Size(201, 6);
            // 
            // menuExit
            // 
            menuExit.Name = "menuExit";
            menuExit.ShortcutKeys = Keys.Alt | Keys.F4;
            menuExit.Size = new Size(204, 22);
            menuExit.Text = "E&xit";
            menuExit.Click += MenuExit_Click;
            // 
            // scanMenu
            // 
            scanMenu.DropDownItems.AddRange(new ToolStripItem[] { menuStartScan, menuStopScan, menuSep4, menuRescanSelected, menuDeleteSelected, menuCopyIp, menuCopyIpPorts, menuSepTools, menuWakeOnLan, menuSepHistory, menuHistory });
            scanMenu.Name = "scanMenu";
            scanMenu.Size = new Size(44, 20);
            scanMenu.Text = "&Scan";
            // 
            // menuStartScan
            // 
            menuStartScan.Name = "menuStartScan";
            menuStartScan.ShortcutKeys = Keys.F5;
            menuStartScan.Size = new Size(327, 22);
            menuStartScan.Text = "&Start Scan";
            menuStartScan.Click += BtnScan_Click;
            // 
            // menuStopScan
            // 
            menuStopScan.Name = "menuStopScan";
            menuStopScan.ShortcutKeys = Keys.Shift | Keys.F5;
            menuStopScan.Size = new Size(327, 22);
            menuStopScan.Text = "&Stop Scan";
            menuStopScan.Click += BtnStop_Click;
            // 
            // menuSep4
            // 
            menuSep4.Name = "menuSep4";
            menuSep4.Size = new Size(324, 6);
            // 
            // menuRescanSelected
            // 
            menuRescanSelected.Name = "menuRescanSelected";
            menuRescanSelected.ShortcutKeys = Keys.Control | Keys.R;
            menuRescanSelected.Size = new Size(327, 22);
            menuRescanSelected.Text = "&Rescan Selected IPs";
            menuRescanSelected.Click += MenuRescanSelected_Click;
            // 
            // menuDeleteSelected
            // 
            menuDeleteSelected.Name = "menuDeleteSelected";
            menuDeleteSelected.ShortcutKeys = Keys.Delete;
            menuDeleteSelected.Size = new Size(327, 22);
            menuDeleteSelected.Text = "&Delete Selected IPs";
            menuDeleteSelected.Click += MenuDeleteSelected_Click;
            // 
            // menuCopyIp
            // 
            menuCopyIp.Name = "menuCopyIp";
            menuCopyIp.ShortcutKeys = Keys.Control | Keys.C;
            menuCopyIp.Size = new Size(327, 22);
            menuCopyIp.Text = "&Copy Selected IP(s)";
            menuCopyIp.Click += MenuCopyIp_Click;
            // 
            // menuCopyIpPorts
            // 
            menuCopyIpPorts.Name = "menuCopyIpPorts";
            menuCopyIpPorts.ShortcutKeys = Keys.Control | Keys.Shift | Keys.C;
            menuCopyIpPorts.Size = new Size(327, 22);
            menuCopyIpPorts.Text = "Copy IP:Por&ts (Ctrl+Shift+C)";
            menuCopyIpPorts.Click += MenuCopyIpPorts_Click;
            // 
            // menuSepTools
            // 
            menuSepTools.Name = "menuSepTools";
            menuSepTools.Size = new Size(324, 6);
            // 
            // menuWakeOnLan
            // 
            menuWakeOnLan.Name = "menuWakeOnLan";
            menuWakeOnLan.Size = new Size(327, 22);
            menuWakeOnLan.Text = "Wake-on-LAN (Send Magic Packet)";
            menuWakeOnLan.Click += MenuWakeOnLan_Click;
            // 
            // menuSepHistory
            // 
            menuSepHistory.Name = "menuSepHistory";
            menuSepHistory.Size = new Size(324, 6);
            // 
            // menuHistory
            // 
            menuHistory.Name = "menuHistory";
            menuHistory.Size = new Size(327, 22);
            menuHistory.Text = "Recent Scans...";
            menuHistory.Click += MenuHistory_Click;
            // 
            // toolsMenu
            // 
            toolsMenu.DropDownItems.AddRange(new ToolStripItem[] { menuPreferences, menuFetchers, menuSep5, menuSelectAlive, menuSelectDead, menuSelectWithPorts, menuSelectWithoutPorts, menuSelectInvert, menuSep6, menuScanStats, menuSepCalc, menuSubnetCalc });
            toolsMenu.Name = "toolsMenu";
            toolsMenu.Size = new Size(47, 20);
            toolsMenu.Text = "&Tools";
            // 
            // menuPreferences
            // 
            menuPreferences.Name = "menuPreferences";
            menuPreferences.Size = new Size(244, 22);
            menuPreferences.Text = "&Preferences...";
            menuPreferences.Click += MenuPreferences_Click;
            // 
            // menuFetchers
            // 
            menuFetchers.Name = "menuFetchers";
            menuFetchers.Size = new Size(244, 22);
            menuFetchers.Text = "Select &Fetchers...";
            menuFetchers.Click += MenuFetchers_Click;
            // 
            // menuSep5
            // 
            menuSep5.Name = "menuSep5";
            menuSep5.Size = new Size(241, 6);
            // 
            // menuSelectAlive
            // 
            menuSelectAlive.Name = "menuSelectAlive";
            menuSelectAlive.Size = new Size(244, 22);
            menuSelectAlive.Text = "Select &Alive Hosts";
            menuSelectAlive.Click += MenuSelectAlive_Click;
            // 
            // menuSelectDead
            // 
            menuSelectDead.Name = "menuSelectDead";
            menuSelectDead.Size = new Size(244, 22);
            menuSelectDead.Text = "Select &Dead Hosts";
            menuSelectDead.Click += MenuSelectDead_Click;
            // 
            // menuSelectWithPorts
            // 
            menuSelectWithPorts.Name = "menuSelectWithPorts";
            menuSelectWithPorts.Size = new Size(244, 22);
            menuSelectWithPorts.Text = "Select Hosts with &Open Ports";
            menuSelectWithPorts.Click += MenuSelectWithPorts_Click;
            // 
            // menuSelectWithoutPorts
            // 
            menuSelectWithoutPorts.Name = "menuSelectWithoutPorts";
            menuSelectWithoutPorts.Size = new Size(244, 22);
            menuSelectWithoutPorts.Text = "Select Hosts &without Open Ports";
            menuSelectWithoutPorts.Click += MenuSelectWithoutPorts_Click;
            // 
            // menuSelectInvert
            // 
            menuSelectInvert.Name = "menuSelectInvert";
            menuSelectInvert.Size = new Size(244, 22);
            menuSelectInvert.Text = "&Invert Selection";
            menuSelectInvert.Click += MenuSelectInvert_Click;
            // 
            // menuSep6
            // 
            menuSep6.Name = "menuSep6";
            menuSep6.Size = new Size(241, 6);
            // 
            // menuScanStats
            // 
            menuScanStats.Name = "menuScanStats";
            menuScanStats.Size = new Size(244, 22);
            menuScanStats.Text = "Scan S&tatistics...";
            menuScanStats.Click += MenuScanStats_Click;
            // 
            // menuSepCalc
            // 
            menuSepCalc.Name = "menuSepCalc";
            menuSepCalc.Size = new Size(241, 6);
            // 
            // menuSubnetCalc
            // 
            menuSubnetCalc.Name = "menuSubnetCalc";
            menuSubnetCalc.Size = new Size(244, 22);
            menuSubnetCalc.Text = "&Subnet Calculator...";
            menuSubnetCalc.Click += MenuSubnetCalc_Click;
            // 
            // menuLanguage
            // 
            menuLanguage.DropDownItems.AddRange(new ToolStripItem[] { menuLangEnglish, menuLangFrench, menuLangSep1, menuLangGerman, menuLangSpanish, menuLangItalian, menuLangPortuguese, menuLangDutch, menuLangRussian, menuLangChinese, menuLangJapanese });
            menuLanguage.Name = "menuLanguage";
            menuLanguage.Size = new Size(71, 20);
            menuLanguage.Text = "&Language";
            // 
            // menuLangEnglish
            // 
            menuLangEnglish.Name = "menuLangEnglish";
            menuLangEnglish.Size = new Size(134, 22);
            menuLangEnglish.Text = "English";
            menuLangEnglish.Click += MenuLangEnglish_Click;
            // 
            // menuLangFrench
            // 
            menuLangFrench.Name = "menuLangFrench";
            menuLangFrench.Size = new Size(134, 22);
            menuLangFrench.Text = "Français";
            menuLangFrench.Click += MenuLangFrench_Click;
            // 
            // menuLangSep1
            // 
            menuLangSep1.Name = "menuLangSep1";
            menuLangSep1.Size = new Size(131, 6);
            // 
            // menuLangGerman
            // 
            menuLangGerman.Name = "menuLangGerman";
            menuLangGerman.Size = new Size(134, 22);
            menuLangGerman.Text = "Deutsch";
            menuLangGerman.Click += MenuLangGerman_Click;
            // 
            // menuLangSpanish
            // 
            menuLangSpanish.Name = "menuLangSpanish";
            menuLangSpanish.Size = new Size(134, 22);
            menuLangSpanish.Text = "Español";
            menuLangSpanish.Click += MenuLangSpanish_Click;
            // 
            // menuLangItalian
            // 
            menuLangItalian.Name = "menuLangItalian";
            menuLangItalian.Size = new Size(134, 22);
            menuLangItalian.Text = "Italiano";
            menuLangItalian.Click += MenuLangItalian_Click;
            // 
            // menuLangPortuguese
            // 
            menuLangPortuguese.Name = "menuLangPortuguese";
            menuLangPortuguese.Size = new Size(134, 22);
            menuLangPortuguese.Text = "Português";
            menuLangPortuguese.Click += MenuLangPortuguese_Click;
            // 
            // menuLangDutch
            // 
            menuLangDutch.Name = "menuLangDutch";
            menuLangDutch.Size = new Size(134, 22);
            menuLangDutch.Text = "Nederlands";
            menuLangDutch.Click += MenuLangDutch_Click;
            // 
            // menuLangRussian
            // 
            menuLangRussian.Name = "menuLangRussian";
            menuLangRussian.Size = new Size(134, 22);
            menuLangRussian.Text = "Русский";
            menuLangRussian.Click += MenuLangRussian_Click;
            // 
            // menuLangChinese
            // 
            menuLangChinese.Name = "menuLangChinese";
            menuLangChinese.Size = new Size(134, 22);
            menuLangChinese.Text = "中文";
            menuLangChinese.Click += MenuLangChinese_Click;
            // 
            // menuLangJapanese
            // 
            menuLangJapanese.Name = "menuLangJapanese";
            menuLangJapanese.Size = new Size(134, 22);
            menuLangJapanese.Text = "日本語";
            menuLangJapanese.Click += MenuLangJapanese_Click;
            // 
            // helpMenu
            // 
            helpMenu.DropDownItems.AddRange(new ToolStripItem[] { menuAbout, menuSep7, menuWebsite, menuFaq, menuReportIssue });
            helpMenu.Name = "helpMenu";
            helpMenu.Size = new Size(44, 20);
            helpMenu.Text = "&Help";
            // 
            // menuAbout
            // 
            menuAbout.Name = "menuAbout";
            menuAbout.Size = new Size(184, 22);
            menuAbout.Text = "&About PSI IP Scanner";
            menuAbout.Click += MenuAbout_Click;
            // 
            // menuSep7
            // 
            menuSep7.Name = "menuSep7";
            menuSep7.Size = new Size(181, 6);
            // 
            // menuWebsite
            // 
            menuWebsite.Name = "menuWebsite";
            menuWebsite.Size = new Size(184, 22);
            menuWebsite.Text = "&Website";
            menuWebsite.Click += MenuWebsite_Click;
            // 
            // menuFaq
            // 
            menuFaq.Name = "menuFaq";
            menuFaq.Size = new Size(184, 22);
            menuFaq.Text = "&FAQ";
            menuFaq.Click += MenuFaq_Click;
            // 
            // menuReportIssue
            // 
            menuReportIssue.Name = "menuReportIssue";
            menuReportIssue.Size = new Size(184, 22);
            menuReportIssue.Text = "&Report an Issue";
            menuReportIssue.Click += MenuReportIssue_Click;
            // 
            // menuExportCsv
            // 
            menuExportCsv.Name = "menuExportCsv";
            menuExportCsv.ShortcutKeys = Keys.Control | Keys.E;
            menuExportCsv.Size = new Size(194, 22);
            menuExportCsv.Text = "Export to CS&V...";
            menuExportCsv.Click += MenuExportCsv_Click;
            // 
            // menuExportTxt
            // 
            menuExportTxt.Name = "menuExportTxt";
            menuExportTxt.Size = new Size(194, 22);
            menuExportTxt.Text = "Export to &TXT...";
            menuExportTxt.Click += MenuExportTxt_Click;
            // 
            // menuExportXml
            // 
            menuExportXml.Name = "menuExportXml";
            menuExportXml.Size = new Size(194, 22);
            menuExportXml.Text = "Export to XM&L...";
            menuExportXml.Click += MenuExportXml_Click;
            // 
            // menuExportSelection
            // 
            menuExportSelection.Name = "menuExportSelection";
            menuExportSelection.Size = new Size(194, 22);
            menuExportSelection.Text = "Export &Selection...";
            menuExportSelection.Click += MenuExportSelection_Click;
            // 
            // panelNetwork
            // 
            panelNetwork.BackColor = SystemColors.Control;
            panelNetwork.Controls.Add(lblNetworkInfo);
            panelNetwork.Dock = DockStyle.Top;
            panelNetwork.Location = new Point(0, 24);
            panelNetwork.Name = "panelNetwork";
            panelNetwork.Padding = new Padding(8, 0, 8, 0);
            panelNetwork.Size = new Size(950, 28);
            panelNetwork.TabIndex = 6;
            // 
            // lblNetworkInfo
            // 
            lblNetworkInfo.Dock = DockStyle.Fill;
            lblNetworkInfo.Font = new Font("Segoe UI", 8F);
            lblNetworkInfo.ForeColor = SystemColors.ControlDarkDark;
            lblNetworkInfo.Location = new Point(8, 0);
            lblNetworkInfo.Name = "lblNetworkInfo";
            lblNetworkInfo.Size = new Size(934, 28);
            lblNetworkInfo.TabIndex = 0;
            lblNetworkInfo.Text = "  Network: Detecting...";
            lblNetworkInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelInput
            // 
            panelInput.BackColor = SystemColors.Control;
            panelInput.Controls.Add(lblStartIp);
            panelInput.Controls.Add(txtStartIp);
            panelInput.Controls.Add(lblEndIp);
            panelInput.Controls.Add(txtEndIp);
            panelInput.Controls.Add(lblCidr);
            panelInput.Controls.Add(txtCidr);
            panelInput.Controls.Add(btnDetect);
            panelInput.Controls.Add(btnScan);
            panelInput.Controls.Add(btnStop);
            panelInput.Dock = DockStyle.Top;
            panelInput.Location = new Point(0, 52);
            panelInput.Name = "panelInput";
            panelInput.Padding = new Padding(8, 6, 8, 6);
            panelInput.Size = new Size(950, 72);
            panelInput.TabIndex = 5;
            // 
            // lblStartIp
            // 
            lblStartIp.AutoSize = true;
            lblStartIp.Font = new Font("Segoe UI", 9F);
            lblStartIp.Location = new Point(10, 14);
            lblStartIp.Name = "lblStartIp";
            lblStartIp.Size = new Size(56, 15);
            lblStartIp.TabIndex = 0;
            lblStartIp.Text = "IP Range:";
            // 
            // txtStartIp
            // 
            txtStartIp.Font = new Font("Segoe UI", 10F);
            txtStartIp.Location = new Point(80, 11);
            txtStartIp.Name = "txtStartIp";
            txtStartIp.Size = new Size(130, 25);
            txtStartIp.TabIndex = 1;
            txtStartIp.Text = "192.168.1.1";
            // 
            // lblEndIp
            // 
            lblEndIp.AutoSize = true;
            lblEndIp.Location = new Point(214, 14);
            lblEndIp.Name = "lblEndIp";
            lblEndIp.Size = new Size(18, 15);
            lblEndIp.TabIndex = 2;
            lblEndIp.Text = "to";
            // 
            // txtEndIp
            // 
            txtEndIp.Font = new Font("Segoe UI", 10F);
            txtEndIp.Location = new Point(232, 11);
            txtEndIp.Name = "txtEndIp";
            txtEndIp.Size = new Size(130, 25);
            txtEndIp.TabIndex = 3;
            txtEndIp.Text = "192.168.1.254";
            // 
            // lblCidr
            // 
            lblCidr.AutoSize = true;
            lblCidr.Font = new Font("Segoe UI", 9F);
            lblCidr.Location = new Point(10, 42);
            lblCidr.Name = "lblCidr";
            lblCidr.Size = new Size(68, 15);
            lblCidr.TabIndex = 9;
            lblCidr.Text = "CIDR (opt.):";
            // 
            // txtCidr
            // 
            txtCidr.Font = new Font("Segoe UI", 10F);
            txtCidr.Location = new Point(80, 38);
            txtCidr.Name = "txtCidr";
            txtCidr.PlaceholderText = "e.g. 192.168.1.0/24";
            txtCidr.Size = new Size(201, 25);
            txtCidr.TabIndex = 10;
            // 
            // btnDetect
            // 
            btnDetect.Cursor = Cursors.Hand;
            btnDetect.Font = new Font("Segoe UI", 8.5F);
            btnDetect.ImageAlign = ContentAlignment.MiddleLeft;
            btnDetect.Location = new Point(456, 10);
            btnDetect.Name = "btnDetect";
            btnDetect.Size = new Size(100, 28);
            btnDetect.TabIndex = 4;
            btnDetect.Text = " Detect";
            btnDetect.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDetect.UseVisualStyleBackColor = true;
            btnDetect.Click += BtnDetect_Click;
            // 
            // btnScan
            // 
            btnScan.Cursor = Cursors.Hand;
            btnScan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnScan.ImageAlign = ContentAlignment.MiddleLeft;
            btnScan.Location = new Point(562, 10);
            btnScan.Name = "btnScan";
            btnScan.Size = new Size(100, 28);
            btnScan.TabIndex = 5;
            btnScan.Text = " Scan";
            btnScan.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnScan.UseVisualStyleBackColor = true;
            btnScan.Click += BtnScan_Click;
            // 
            // btnStop
            // 
            btnStop.Cursor = Cursors.Hand;
            btnStop.Enabled = false;
            btnStop.Font = new Font("Segoe UI", 8.5F);
            btnStop.ImageAlign = ContentAlignment.MiddleLeft;
            btnStop.Location = new Point(668, 10);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(100, 28);
            btnStop.TabIndex = 6;
            btnStop.Text = " Stop";
            btnStop.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += BtnStop_Click;
            // 
            // panelPorts
            // 
            panelPorts.BackColor = SystemColors.Control;
            panelPorts.Controls.Add(lblPorts);
            panelPorts.Controls.Add(txtPorts);
            panelPorts.Dock = DockStyle.Top;
            panelPorts.Location = new Point(0, 124);
            panelPorts.Name = "panelPorts";
            panelPorts.Padding = new Padding(8, 6, 8, 6);
            panelPorts.Size = new Size(950, 38);
            panelPorts.TabIndex = 4;
            // 
            // lblPorts
            // 
            lblPorts.AutoSize = true;
            lblPorts.Font = new Font("Segoe UI", 9F);
            lblPorts.Location = new Point(10, 9);
            lblPorts.Name = "lblPorts";
            lblPorts.Size = new Size(37, 15);
            lblPorts.TabIndex = 0;
            lblPorts.Text = "Ports:";
            // 
            // txtPorts
            // 
            txtPorts.Font = new Font("Segoe UI", 9.5F);
            txtPorts.Location = new Point(80, 6);
            txtPorts.Name = "txtPorts";
            txtPorts.Size = new Size(560, 24);
            txtPorts.TabIndex = 1;
            txtPorts.Text = "21, 22, 23, 25, 53, 80, 110, 139, 443, 445, 3389, 8080";
            // 
            // panelOptions
            // 
            panelOptions.BackColor = SystemColors.Control;
            panelOptions.Controls.Add(chkResolveHostname);
            panelOptions.Controls.Add(chkResolveMac);
            panelOptions.Controls.Add(chkScanPorts);
            panelOptions.Controls.Add(lblThreads);
            panelOptions.Controls.Add(numThreads);
            panelOptions.Controls.Add(lblTimeout);
            panelOptions.Controls.Add(numTimeout);
            panelOptions.Dock = DockStyle.Top;
            panelOptions.Location = new Point(0, 162);
            panelOptions.Name = "panelOptions";
            panelOptions.Padding = new Padding(8, 6, 8, 6);
            panelOptions.Size = new Size(950, 36);
            panelOptions.TabIndex = 3;
            // 
            // chkResolveHostname
            // 
            chkResolveHostname.AutoSize = true;
            chkResolveHostname.Checked = true;
            chkResolveHostname.CheckState = CheckState.Checked;
            chkResolveHostname.Font = new Font("Segoe UI", 8.5F);
            chkResolveHostname.Location = new Point(10, 9);
            chkResolveHostname.Name = "chkResolveHostname";
            chkResolveHostname.Size = new Size(129, 19);
            chkResolveHostname.TabIndex = 0;
            chkResolveHostname.Text = "Resolve Hostnames";
            // 
            // chkResolveMac
            // 
            chkResolveMac.AutoSize = true;
            chkResolveMac.Checked = true;
            chkResolveMac.CheckState = CheckState.Checked;
            chkResolveMac.Font = new Font("Segoe UI", 8.5F);
            chkResolveMac.Location = new Point(155, 9);
            chkResolveMac.Name = "chkResolveMac";
            chkResolveMac.Size = new Size(96, 19);
            chkResolveMac.TabIndex = 1;
            chkResolveMac.Text = "Resolve MAC";
            // 
            // chkScanPorts
            // 
            chkScanPorts.AutoSize = true;
            chkScanPorts.Checked = true;
            chkScanPorts.CheckState = CheckState.Checked;
            chkScanPorts.Font = new Font("Segoe UI", 8.5F);
            chkScanPorts.Location = new Point(275, 9);
            chkScanPorts.Name = "chkScanPorts";
            chkScanPorts.Size = new Size(81, 19);
            chkScanPorts.TabIndex = 2;
            chkScanPorts.Text = "Scan Ports";
            // 
            // lblThreads
            // 
            lblThreads.AutoSize = true;
            lblThreads.Font = new Font("Segoe UI", 8.5F);
            lblThreads.Location = new Point(395, 9);
            lblThreads.Name = "lblThreads";
            lblThreads.Size = new Size(52, 15);
            lblThreads.TabIndex = 3;
            lblThreads.Text = "Threads:";
            // 
            // numThreads
            // 
            numThreads.Font = new Font("Segoe UI", 8.5F);
            numThreads.Location = new Point(448, 6);
            numThreads.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numThreads.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numThreads.Name = "numThreads";
            numThreads.Size = new Size(55, 23);
            numThreads.TabIndex = 4;
            numThreads.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblTimeout
            // 
            lblTimeout.AutoSize = true;
            lblTimeout.Font = new Font("Segoe UI", 8.5F);
            lblTimeout.Location = new Point(515, 9);
            lblTimeout.Name = "lblTimeout";
            lblTimeout.Size = new Size(55, 15);
            lblTimeout.TabIndex = 5;
            lblTimeout.Text = "Timeout:";
            // 
            // numTimeout
            // 
            numTimeout.Font = new Font("Segoe UI", 8.5F);
            numTimeout.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numTimeout.Location = new Point(570, 6);
            numTimeout.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numTimeout.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            numTimeout.Name = "numTimeout";
            numTimeout.Size = new Size(55, 23);
            numTimeout.TabIndex = 6;
            numTimeout.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // panelSearch
            // 
            panelSearch.Controls.Add(txtSearch);
            panelSearch.Controls.Add(lblSearch);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(0, 198);
            panelSearch.Name = "panelSearch";
            panelSearch.Padding = new Padding(4, 4, 4, 0);
            panelSearch.Size = new Size(950, 30);
            panelSearch.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.Location = new Point(64, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Filter by IP, hostname, MAC, port...";
            txtSearch.Size = new Size(882, 23);
            txtSearch.TabIndex = 0;
            // 
            // lblSearch
            // 
            lblSearch.Dock = DockStyle.Left;
            lblSearch.Font = new Font("Segoe UI", 8.5F);
            lblSearch.Location = new Point(4, 4);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(60, 26);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "  Search:";
            lblSearch.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // listViewResults
            // 
            listViewResults.Columns.AddRange(new ColumnHeader[] { colStatus, colIp, colPing, colHostname, colMac, colVendor, colPorts });
            listViewResults.ContextMenuStrip = contextMenu;
            listViewResults.Dock = DockStyle.Fill;
            listViewResults.Font = new Font("Segoe UI", 9F);
            listViewResults.FullRowSelect = true;
            listViewResults.GridLines = true;
            listViewResults.Location = new Point(0, 228);
            listViewResults.Name = "listViewResults";
            listViewResults.Size = new Size(950, 310);
            listViewResults.SmallImageList = imageListStatus;
            listViewResults.TabIndex = 1;
            listViewResults.UseCompatibleStateImageBehavior = false;
            listViewResults.View = View.Details;
            listViewResults.ColumnClick += ListViewResults_ColumnClick;
            listViewResults.SelectedIndexChanged += ListViewResults_SelectedIndexChanged;
            listViewResults.DoubleClick += ListViewResults_DoubleClick;
            // 
            // colStatus
            // 
            colStatus.Text = "";
            colStatus.Width = 22;
            // 
            // colIp
            // 
            colIp.Text = "IP Address";
            colIp.Width = 130;
            // 
            // colPing
            // 
            colPing.Text = "Ping";
            // 
            // colHostname
            // 
            colHostname.Text = "Hostname";
            colHostname.Width = 180;
            // 
            // colMac
            // 
            colMac.Text = "MAC Address";
            colMac.Width = 170;
            // 
            // colVendor
            // 
            colVendor.Text = "Vendor";
            colVendor.Width = 180;
            // 
            // colPorts
            // 
            colPorts.Text = "Open Ports";
            colPorts.Width = 85;
            // 
            // contextMenu
            // 
            contextMenu.ImageScalingSize = new Size(20, 20);
            contextMenu.Items.AddRange(new ToolStripItem[] { ctxCopyIp, ctxCopyAll, ctxRescan, ctxDelete, ctxSep1, ctxOpenHttp, ctxTelnet });
            contextMenu.Name = "contextMenu";
            contextMenu.Size = new Size(203, 142);
            // 
            // ctxCopyIp
            // 
            ctxCopyIp.Name = "ctxCopyIp";
            ctxCopyIp.Size = new Size(202, 22);
            ctxCopyIp.Text = "Copy IP Address";
            ctxCopyIp.Click += CtxCopyIp_Click;
            // 
            // ctxCopyAll
            // 
            ctxCopyAll.Name = "ctxCopyAll";
            ctxCopyAll.Size = new Size(202, 22);
            ctxCopyAll.Text = "Copy All Host Info";
            ctxCopyAll.Click += CtxCopyAll_Click;
            // 
            // ctxRescan
            // 
            ctxRescan.Name = "ctxRescan";
            ctxRescan.Size = new Size(202, 22);
            ctxRescan.Text = "Rescan IP(s)";
            ctxRescan.Click += MenuRescanSelected_Click;
            // 
            // ctxDelete
            // 
            ctxDelete.Name = "ctxDelete";
            ctxDelete.Size = new Size(202, 22);
            ctxDelete.Text = "Delete IP(s)";
            ctxDelete.Click += MenuDeleteSelected_Click;
            // 
            // ctxSep1
            // 
            ctxSep1.Name = "ctxSep1";
            ctxSep1.Size = new Size(199, 6);
            // 
            // ctxOpenHttp
            // 
            ctxOpenHttp.Name = "ctxOpenHttp";
            ctxOpenHttp.Size = new Size(202, 22);
            ctxOpenHttp.Text = "Open in Browser (HTTP)";
            ctxOpenHttp.Click += CtxOpenHttp_Click;
            // 
            // ctxTelnet
            // 
            ctxTelnet.Enabled = false;
            ctxTelnet.Name = "ctxTelnet";
            ctxTelnet.Size = new Size(202, 22);
            ctxTelnet.Text = "Open Telnet";
            // 
            // imageListStatus
            // 
            imageListStatus.ColorDepth = ColorDepth.Depth32Bit;
            imageListStatus.ImageSize = new Size(12, 12);
            imageListStatus.TransparentColor = Color.Transparent;
            // 
            // progressBar
            // 
            progressBar.Dock = DockStyle.Bottom;
            progressBar.Location = new Point(0, 538);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(950, 18);
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.TabIndex = 7;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblAlive, lblDead, lblTotal, lblTime });
            statusStrip.Location = new Point(0, 556);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(950, 24);
            statusStrip.TabIndex = 8;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(688, 19);
            lblStatus.Spring = true;
            lblStatus.Text = "Ready";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAlive
            // 
            lblAlive.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblAlive.ForeColor = Color.Green;
            lblAlive.Name = "lblAlive";
            lblAlive.Size = new Size(65, 19);
            lblAlive.Text = " ● Alive: 0 ";
            // 
            // lblDead
            // 
            lblDead.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblDead.ForeColor = Color.Red;
            lblDead.Name = "lblDead";
            lblDead.Size = new Size(66, 19);
            lblDead.Text = " ● Dead: 0 ";
            // 
            // lblTotal
            // 
            lblTotal.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(55, 19);
            lblTotal.Text = " Total: 0 ";
            // 
            // lblTime
            // 
            lblTime.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(61, 19);
            lblTime.Text = " Time: 0s ";
            // 
            // imageListFlags
            // 
            imageListFlags.ColorDepth = ColorDepth.Depth32Bit;
            imageListFlags.ImageSize = new Size(16, 12);
            imageListFlags.TransparentColor = Color.Transparent;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(950, 580);
            Controls.Add(listViewResults);
            Controls.Add(panelSearch);
            Controls.Add(panelOptions);
            Controls.Add(panelPorts);
            Controls.Add(panelInput);
            Controls.Add(panelNetwork);
            Controls.Add(progressBar);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(779, 478);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PSI IP Scanner";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            panelNetwork.ResumeLayout(false);
            panelInput.ResumeLayout(false);
            panelInput.PerformLayout();
            panelPorts.ResumeLayout(false);
            panelPorts.PerformLayout();
            panelOptions.ResumeLayout(false);
            panelOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numThreads).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTimeout).EndInit();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            contextMenu.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem fileMenu;
        private ToolStripMenuItem scanMenu;
        private ToolStripMenuItem toolsMenu;
        private ToolStripMenuItem helpMenu;
        private ToolStripMenuItem menuSelectPorts;
        private ToolStripSeparator menuSep1;
        private ToolStripMenuItem menuFavorites;
        private ToolStripSeparator menuSep2;
        private ToolStripMenuItem menuExportCsv;
        private ToolStripMenuItem menuExportTxt;
        private ToolStripMenuItem menuExportXml;
        private ToolStripMenuItem menuExportJson;
        private ToolStripMenuItem menuExportHtml;
        private ToolStripMenuItem menuExportSelection;
        private ToolStripSeparator menuSep3;
        private ToolStripMenuItem menuExit;
        private ToolStripMenuItem menuStartScan;
        private ToolStripMenuItem menuStopScan;
        private ToolStripSeparator menuSep4;
        private ToolStripMenuItem menuRescanSelected;
        private ToolStripMenuItem menuDeleteSelected;
        private ToolStripMenuItem menuCopyIp;
        private ToolStripMenuItem menuCopyIpPorts;
        private ToolStripSeparator menuSepTools;
        private ToolStripMenuItem menuWakeOnLan;
        private ToolStripSeparator menuSepHistory;
        private ToolStripMenuItem menuHistory;
        private ToolStripMenuItem menuPreferences;
        private ToolStripMenuItem menuFetchers;
        private ToolStripSeparator menuSep5;
        private ToolStripMenuItem menuSelectAlive;
        private ToolStripMenuItem menuSelectDead;
        private ToolStripMenuItem menuSelectWithPorts;
        private ToolStripMenuItem menuSelectWithoutPorts;
        private ToolStripMenuItem menuSelectInvert;
        private ToolStripSeparator menuSep6;
        private ToolStripMenuItem menuScanStats;
        private ToolStripSeparator menuSepCalc;
        private ToolStripMenuItem menuSubnetCalc;
        private ToolStripMenuItem menuAbout;
        private ToolStripSeparator menuSep7;
        private ToolStripMenuItem menuWebsite;
        private ToolStripMenuItem menuFaq;
        private ToolStripMenuItem menuReportIssue;

        private Panel panelNetwork;
        private Label lblNetworkInfo;
        private Panel panelInput;
        private Label lblStartIp;
        private Label lblEndIp;
        private TextBox txtStartIp;
        private TextBox txtEndIp;
        private Label lblCidr;
        private TextBox txtCidr;
        private Button btnScan;
        private Button btnStop;
        private Button btnDetect;
        private Panel panelPorts;
        private Label lblPorts;
        private TextBox txtPorts;
        private Panel panelOptions;
        private CheckBox chkResolveHostname;
        private CheckBox chkResolveMac;
        private CheckBox chkScanPorts;
        private Label lblThreads;
        private NumericUpDown numThreads;
        private Label lblTimeout;
        private NumericUpDown numTimeout;
        private ListView listViewResults;
        private Panel panelSearch;
        private TextBox txtSearch;
        private Label lblSearch;
        private ColumnHeader colStatus;
        private ColumnHeader colIp;
        private ColumnHeader colPing;
        private ColumnHeader colHostname;
        private ColumnHeader colMac;
        private ColumnHeader colVendor;
        private ColumnHeader colPorts;
        private ProgressBar progressBar;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblAlive;
        private ToolStripStatusLabel lblDead;
        private ToolStripStatusLabel lblTotal;
        private ToolStripStatusLabel lblTime;
        private ImageList imageListStatus;

        private ContextMenuStrip contextMenu;
        private ToolStripMenuItem ctxCopyIp;
        private ToolStripMenuItem ctxCopyAll;
        private ToolStripMenuItem ctxRescan;
        private ToolStripMenuItem ctxDelete;
        private ToolStripSeparator ctxSep1;
        private ToolStripMenuItem ctxOpenHttp;
        private ToolStripMenuItem ctxTelnet;
        private ToolStripMenuItem menuLanguage;
        private ToolStripMenuItem menuLangEnglish;
        private ToolStripMenuItem menuLangFrench;
        private ToolStripSeparator menuLangSep1;
        private ToolStripMenuItem menuLangGerman;
        private ToolStripMenuItem menuLangSpanish;
        private ToolStripMenuItem menuLangItalian;
        private ToolStripMenuItem menuLangPortuguese;
        private ToolStripMenuItem menuLangDutch;
        private ToolStripMenuItem menuLangRussian;
        private ToolStripMenuItem menuLangChinese;
        private ToolStripMenuItem menuLangJapanese;
        private ImageList imageListFlags;
    }
}
