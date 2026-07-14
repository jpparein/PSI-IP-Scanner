namespace PSI_IP_Scanner
{
    partial class PortsForm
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
            this.listViewPorts = new ListView();
            this.colPort = new ColumnHeader();
            this.colState = new ColumnHeader();
            this.colService = new ColumnHeader();
            this.btnClose = new Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTitle.Location = new Point(15, 15);
            this.lblTitle.Text = "Open Ports - 192.168.1.1";

            // listViewPorts
            this.listViewPorts.Dock = DockStyle.Fill;
            this.listViewPorts.View = View.Details;
            this.listViewPorts.FullRowSelect = true;
            this.listViewPorts.GridLines = true;
            this.listViewPorts.Columns.AddRange(new ColumnHeader[] {
                this.colPort, this.colState, this.colService });

            this.colPort.Text = "Port";
            this.colPort.Width = 80;
            this.colState.Text = "State";
            this.colState.Width = 80;
            this.colService.Text = "Service";
            this.colService.Width = 200;

            // btnClose
            this.btnClose.Dock = DockStyle.Bottom;
            this.btnClose.Height = 35;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new EventHandler(this.BtnClose_Click);

            // PortsForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(370, 350);
            this.Controls.Add(this.listViewPorts);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Port Details";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private ListView listViewPorts;
        private ColumnHeader colPort;
        private ColumnHeader colState;
        private ColumnHeader colService;
        private Button btnClose;

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
