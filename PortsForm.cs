using PSI_IP_Scanner.Models;
using PSI_IP_Scanner.Services;

namespace PSI_IP_Scanner
{
    public partial class PortsForm : Form
    {
        private static readonly Dictionary<int, string> CommonPorts = new()
        {
            { 20, "FTP Data" },
            { 21, "FTP Control" },
            { 22, "SSH" },
            { 23, "Telnet" },
            { 25, "SMTP" },
            { 53, "DNS" },
            { 80, "HTTP" },
            { 110, "POP3" },
            { 135, "RPC" },
            { 137, "NetBIOS" },
            { 138, "NetBIOS" },
            { 139, "NetBIOS" },
            { 143, "IMAP" },
            { 443, "HTTPS" },
            { 445, "SMB" },
            { 993, "IMAPS" },
            { 995, "POP3S" },
            { 3306, "MySQL" },
            { 3389, "RDP" },
            { 5432, "PostgreSQL" },
            { 5900, "VNC" },
            { 8080, "HTTP Proxy" },
            { 8443, "HTTPS Alt" }
        };

        public PortsForm(HostInfo host)
        {
            InitializeComponent();
            Program.SetAppIcon(this);
            ApplyTexts();
            lblTitle.Text = LocalizationHelper.Get("Ports.lblTitle", host.IpAddress);

            foreach (var port in host.OpenPorts)
            {
                var item = new ListViewItem(port.ToString());
                item.SubItems.Add(LocalizationHelper.Get("Ports.StateOpen"));
                item.SubItems.Add(CommonPorts.TryGetValue(port, out var service) ? service : LocalizationHelper.Get("Ports.StateUnknown"));
                listViewPorts.Items.Add(item);
            }
        }

        private void ApplyTexts()
        {
            this.Text = LocalizationHelper.Get("Ports.WindowTitle");
            btnClose.Text = LocalizationHelper.Get("Ports.btnClose");
            colPort.Text = LocalizationHelper.Get("Ports.ColPort");
            colState.Text = LocalizationHelper.Get("Ports.ColState");
            colService.Text = LocalizationHelper.Get("Ports.ColService");
        }
    }
}
