namespace PSI_IP_Scanner
{
    partial class AboutForm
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
            this.lblVersion = new Label();
            this.lblDescription = new Label();
            this.lblCopyright = new Label();
            this.lblWebsite = new LinkLabel();
            this.btnClose = new Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Text = "PSI IP Scanner";

            // lblVersion
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new Font("Segoe UI", 10F);
            this.lblVersion.ForeColor = Color.Gray;
            this.lblVersion.Location = new Point(22, 55);
            this.lblVersion.Text = "Version 1.0.0";

            // lblDescription
            this.lblDescription.Font = new Font("Segoe UI", 9F);
            this.lblDescription.Location = new Point(22, 85);
            this.lblDescription.Size = new Size(350, 60);
            this.lblDescription.Text = "A fast and friendly IP address and port scanner.\n" +
                "Inspired by Angry IP Scanner.\n\n" +
                "Features: Multi-threaded scanning, hostname resolution,\n" +
                "MAC address detection, port scanning, and export.";

            // lblCopyright
            this.lblCopyright.Font = new Font("Segoe UI", 9F);
            this.lblCopyright.ForeColor = Color.Gray;
            this.lblCopyright.Location = new Point(22, 150);
            this.lblCopyright.Text = "© 2026 PSI IP Scanner. All rights reserved.";

            // lblWebsite
            this.lblWebsite.Font = new Font("Segoe UI", 9F);
            this.lblWebsite.Location = new Point(22, 175);
            this.lblWebsite.Text = "https://github.com/psiipscanner";
            this.lblWebsite.LinkArea = new LinkArea(0, lblWebsite.Text.Length);
            this.lblWebsite.LinkClicked += new LinkLabelLinkClickedEventHandler(this.Website_LinkClicked);

            // btnClose
            this.btnClose.Location = new Point(300, 210);
            this.btnClose.Size = new Size(80, 30);
            this.btnClose.Text = "Close";
            this.btnClose.Click += new EventHandler(this.BtnClose_Click);

            // AboutForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(400, 250);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblCopyright);
            this.Controls.Add(this.lblWebsite);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "About PSI IP Scanner";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblVersion;
        private Label lblDescription;
        private Label lblCopyright;
        private LinkLabel lblWebsite;
        private Button btnClose;

        private void Website_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = lblWebsite.Text,
                    UseShellExecute = true
                });
            }
            catch { }
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
