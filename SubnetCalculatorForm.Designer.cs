namespace PSI_IP_Scanner
{
    partial class SubnetCalculatorForm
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
            this.lblTitle = new Label();
            this.lblIp = new Label();
            this.txtIp = new TextBox();
            this.lblCidrSlash = new Label();
            this.txtCidr = new TextBox();
            this.btnCalculate = new Button();
            this.btnClear = new Button();
            this.btnCopy = new Button();
            this.btnUseInScan = new Button();

            this.grpResults = new GroupBox();
            this.lblNetworkLabel = new Label();
            this.lblNetwork = new Label();
            this.lblBroadcastLabel = new Label();
            this.lblBroadcast = new Label();
            this.lblFirstUsableLabel = new Label();
            this.lblFirstUsable = new Label();
            this.lblLastUsableLabel = new Label();
            this.lblLastUsable = new Label();
            this.lblTotalHostsLabel = new Label();
            this.lblTotalHosts = new Label();
            this.lblMaskLabel = new Label();
            this.lblMask = new Label();
            this.lblWildcardLabel = new Label();
            this.lblWildcard = new Label();
            this.lblClassLabel = new Label();
            this.lblClass = new Label();
            this.lblPrivatePublicLabel = new Label();
            this.lblPrivatePublic = new Label();

            this.grpBinary = new GroupBox();
            this.lblBinaryIpLabel = new Label();
            this.lblBinaryIp = new Label();
            this.lblBinaryMaskLabel = new Label();
            this.lblBinaryMask = new Label();
            this.lblBinaryNetworkLabel = new Label();
            this.lblBinaryNetwork = new Label();

            this.lblStatus = new Label();

            this.SuspendLayout();
            this.grpResults.SuspendLayout();
            this.grpBinary.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(16, 12);
            this.lblTitle.Text = "Subnet Calculator";

            // lblIp
            this.lblIp.AutoSize = true;
            this.lblIp.Location = new Point(16, 52);
            this.lblIp.Text = "IP Address:";

            // txtIp
            this.txtIp.Location = new Point(100, 49);
            this.txtIp.Size = new Size(150, 27);
            this.txtIp.PlaceholderText = "192.168.1.0";

            // lblCidrSlash
            this.lblCidrSlash.AutoSize = true;
            this.lblCidrSlash.Location = new Point(258, 52);
            this.lblCidrSlash.Text = "/";

            // txtCidr
            this.txtCidr.Location = new Point(270, 49);
            this.txtCidr.Size = new Size(50, 27);
            this.txtCidr.PlaceholderText = "24";

            // btnCalculate
            this.btnCalculate.Location = new Point(340, 48);
            this.btnCalculate.Size = new Size(90, 29);
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.Click += BtnCalculate_Click;

            // btnClear
            this.btnClear.Location = new Point(438, 48);
            this.btnClear.Size = new Size(70, 29);
            this.btnClear.Text = "Clear";
            this.btnClear.Click += BtnClear_Click;

            // grpResults
            this.grpResults.Location = new Point(16, 90);
            this.grpResults.Size = new Size(490, 260);
            this.grpResults.Text = "Results";
            this.grpResults.Controls.Add(this.lblNetworkLabel);
            this.grpResults.Controls.Add(this.lblNetwork);
            this.grpResults.Controls.Add(this.lblBroadcastLabel);
            this.grpResults.Controls.Add(this.lblBroadcast);
            this.grpResults.Controls.Add(this.lblFirstUsableLabel);
            this.grpResults.Controls.Add(this.lblFirstUsable);
            this.grpResults.Controls.Add(this.lblLastUsableLabel);
            this.grpResults.Controls.Add(this.lblLastUsable);
            this.grpResults.Controls.Add(this.lblTotalHostsLabel);
            this.grpResults.Controls.Add(this.lblTotalHosts);
            this.grpResults.Controls.Add(this.lblMaskLabel);
            this.grpResults.Controls.Add(this.lblMask);
            this.grpResults.Controls.Add(this.lblWildcardLabel);
            this.grpResults.Controls.Add(this.lblWildcard);
            this.grpResults.Controls.Add(this.lblClassLabel);
            this.grpResults.Controls.Add(this.lblClass);
            this.grpResults.Controls.Add(this.lblPrivatePublicLabel);
            this.grpResults.Controls.Add(this.lblPrivatePublic);

            int y = 25;
            int labelX = 15;
            int valueX = 160;
            int rowH = 26;

            // Network
            this.lblNetworkLabel.AutoSize = true;
            this.lblNetworkLabel.Location = new Point(labelX, y);
            this.lblNetworkLabel.Text = "Network Address:";
            this.lblNetwork.AutoSize = true;
            this.lblNetwork.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblNetwork.Location = new Point(valueX, y);
            this.lblNetwork.Text = "-";

            y += rowH;
            // Broadcast
            this.lblBroadcastLabel.AutoSize = true;
            this.lblBroadcastLabel.Location = new Point(labelX, y);
            this.lblBroadcastLabel.Text = "Broadcast Address:";
            this.lblBroadcast.AutoSize = true;
            this.lblBroadcast.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBroadcast.Location = new Point(valueX, y);
            this.lblBroadcast.Text = "-";

            y += rowH;
            // First Usable
            this.lblFirstUsableLabel.AutoSize = true;
            this.lblFirstUsableLabel.Location = new Point(labelX, y);
            this.lblFirstUsableLabel.Text = "First Usable Host:";
            this.lblFirstUsable.AutoSize = true;
            this.lblFirstUsable.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblFirstUsable.Location = new Point(valueX, y);
            this.lblFirstUsable.Text = "-";

            y += rowH;
            // Last Usable
            this.lblLastUsableLabel.AutoSize = true;
            this.lblLastUsableLabel.Location = new Point(labelX, y);
            this.lblLastUsableLabel.Text = "Last Usable Host:";
            this.lblLastUsable.AutoSize = true;
            this.lblLastUsable.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblLastUsable.Location = new Point(valueX, y);
            this.lblLastUsable.Text = "-";

            y += rowH;
            // Total Hosts
            this.lblTotalHostsLabel.AutoSize = true;
            this.lblTotalHostsLabel.Location = new Point(labelX, y);
            this.lblTotalHostsLabel.Text = "Total Usable Hosts:";
            this.lblTotalHosts.AutoSize = true;
            this.lblTotalHosts.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTotalHosts.Location = new Point(valueX, y);
            this.lblTotalHosts.Text = "-";

            y += rowH;
            // Mask
            this.lblMaskLabel.AutoSize = true;
            this.lblMaskLabel.Location = new Point(labelX, y);
            this.lblMaskLabel.Text = "Subnet Mask:";
            this.lblMask.AutoSize = true;
            this.lblMask.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblMask.Location = new Point(valueX, y);
            this.lblMask.Text = "-";

            y += rowH;
            // Wildcard
            this.lblWildcardLabel.AutoSize = true;
            this.lblWildcardLabel.Location = new Point(labelX, y);
            this.lblWildcardLabel.Text = "Wildcard Mask:";
            this.lblWildcard.AutoSize = true;
            this.lblWildcard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblWildcard.Location = new Point(valueX, y);
            this.lblWildcard.Text = "-";

            y += rowH;
            // Class
            this.lblClassLabel.AutoSize = true;
            this.lblClassLabel.Location = new Point(labelX, y);
            this.lblClassLabel.Text = "IP Class:";
            this.lblClass.AutoSize = true;
            this.lblClass.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblClass.Location = new Point(valueX, y);
            this.lblClass.Text = "-";

            y += rowH;
            // Private/Public
            this.lblPrivatePublicLabel.AutoSize = true;
            this.lblPrivatePublicLabel.Location = new Point(labelX, y);
            this.lblPrivatePublicLabel.Text = "Type:";
            this.lblPrivatePublic.AutoSize = true;
            this.lblPrivatePublic.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblPrivatePublic.Location = new Point(valueX, y);
            this.lblPrivatePublic.Text = "-";

            // grpBinary
            this.grpBinary.Location = new Point(16, 360);
            this.grpBinary.Size = new Size(490, 110);
            this.grpBinary.Text = "Binary Representation";
            this.grpBinary.Controls.Add(this.lblBinaryIpLabel);
            this.grpBinary.Controls.Add(this.lblBinaryIp);
            this.grpBinary.Controls.Add(this.lblBinaryMaskLabel);
            this.grpBinary.Controls.Add(this.lblBinaryMask);
            this.grpBinary.Controls.Add(this.lblBinaryNetworkLabel);
            this.grpBinary.Controls.Add(this.lblBinaryNetwork);

            int by = 22;
            this.lblBinaryIpLabel.AutoSize = true;
            this.lblBinaryIpLabel.Location = new Point(15, by);
            this.lblBinaryIpLabel.Text = "IP:";
            this.lblBinaryIp.Font = new Font("Consolas", 8.5F);
            this.lblBinaryIp.Location = new Point(55, by);
            this.lblBinaryIp.Size = new Size(420, 15);
            this.lblBinaryIp.Text = "-";

            by += 26;
            this.lblBinaryMaskLabel.AutoSize = true;
            this.lblBinaryMaskLabel.Location = new Point(15, by);
            this.lblBinaryMaskLabel.Text = "Mask:";
            this.lblBinaryMask.Font = new Font("Consolas", 8.5F);
            this.lblBinaryMask.Location = new Point(55, by);
            this.lblBinaryMask.Size = new Size(420, 15);
            this.lblBinaryMask.Text = "-";

            by += 26;
            this.lblBinaryNetworkLabel.AutoSize = true;
            this.lblBinaryNetworkLabel.Location = new Point(15, by);
            this.lblBinaryNetworkLabel.Text = "Network:";
            this.lblBinaryNetwork.Font = new Font("Consolas", 8.5F);
            this.lblBinaryNetwork.Location = new Point(55, by);
            this.lblBinaryNetwork.Size = new Size(420, 15);
            this.lblBinaryNetwork.Text = "-";

            // btnCopy
            this.btnCopy.Location = new Point(16, 480);
            this.btnCopy.Size = new Size(150, 29);
            this.btnCopy.Text = "Copy Results";
            this.btnCopy.Click += BtnCopy_Click;

            // btnUseInScan
            this.btnUseInScan.Location = new Point(175, 480);
            this.btnUseInScan.Size = new Size(200, 29);
            this.btnUseInScan.Text = "Use Range in Scan";
            this.btnUseInScan.Click += BtnUseInScan_Click;

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = Color.Green;
            this.lblStatus.Location = new Point(16, 515);
            this.lblStatus.Text = "";

            this.grpResults.ResumeLayout(false);
            this.grpResults.PerformLayout();
            this.grpBinary.ResumeLayout(false);
            this.grpBinary.PerformLayout();

            // SubnetCalculatorForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(522, 545);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblIp);
            this.Controls.Add(this.txtIp);
            this.Controls.Add(this.lblCidrSlash);
            this.Controls.Add(this.txtCidr);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.grpResults);
            this.Controls.Add(this.grpBinary);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnUseInScan);
            this.Controls.Add(this.lblStatus);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Subnet Calculator - PSI IP Scanner";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblIp;
        private TextBox txtIp;
        private Label lblCidrSlash;
        private TextBox txtCidr;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnCopy;
        private Button btnUseInScan;
        private Label lblStatus;

        private GroupBox grpResults;
        private Label lblNetworkLabel;
        private Label lblNetwork;
        private Label lblBroadcastLabel;
        private Label lblBroadcast;
        private Label lblFirstUsableLabel;
        private Label lblFirstUsable;
        private Label lblLastUsableLabel;
        private Label lblLastUsable;
        private Label lblTotalHostsLabel;
        private Label lblTotalHosts;
        private Label lblMaskLabel;
        private Label lblMask;
        private Label lblWildcardLabel;
        private Label lblWildcard;
        private Label lblClassLabel;
        private Label lblClass;
        private Label lblPrivatePublicLabel;
        private Label lblPrivatePublic;

        private GroupBox grpBinary;
        private Label lblBinaryIpLabel;
        private Label lblBinaryIp;
        private Label lblBinaryMaskLabel;
        private Label lblBinaryMask;
        private Label lblBinaryNetworkLabel;
        private Label lblBinaryNetwork;
    }
}
