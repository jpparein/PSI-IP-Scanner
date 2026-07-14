using PSI_IP_Scanner.Services;

namespace PSI_IP_Scanner
{
    public partial class SubnetCalculatorForm : Form
    {
        public string StartIp { get; private set; } = string.Empty;
        public string EndIp { get; private set; } = string.Empty;

        public SubnetCalculatorForm()
        {
            InitializeComponent();
            Program.SetAppIcon(this);
            ApplyTexts();
        }

        private void ApplyTexts()
        {
            this.Text = LocalizationHelper.Get("SubnetCalc.WindowTitle");
            lblTitle.Text = LocalizationHelper.Get("SubnetCalc.Title");
            lblIp.Text = LocalizationHelper.Get("SubnetCalc.lblIp");
            lblCidrSlash.Text = LocalizationHelper.Get("SubnetCalc.lblCidrSlash");
            btnCalculate.Text = LocalizationHelper.Get("SubnetCalc.btnCalculate");
            btnClear.Text = LocalizationHelper.Get("SubnetCalc.btnClear");
            grpResults.Text = LocalizationHelper.Get("SubnetCalc.grpResults");
            lblNetworkLabel.Text = LocalizationHelper.Get("SubnetCalc.NetworkAddress");
            lblBroadcastLabel.Text = LocalizationHelper.Get("SubnetCalc.BroadcastAddress");
            lblFirstUsableLabel.Text = LocalizationHelper.Get("SubnetCalc.FirstUsable");
            lblLastUsableLabel.Text = LocalizationHelper.Get("SubnetCalc.LastUsable");
            lblTotalHostsLabel.Text = LocalizationHelper.Get("SubnetCalc.TotalHosts");
            lblMaskLabel.Text = LocalizationHelper.Get("SubnetCalc.SubnetMask");
            lblWildcardLabel.Text = LocalizationHelper.Get("SubnetCalc.WildcardMask");
            lblClassLabel.Text = LocalizationHelper.Get("SubnetCalc.IPClass");
            lblPrivatePublicLabel.Text = LocalizationHelper.Get("SubnetCalc.TypeLabel");
            grpBinary.Text = LocalizationHelper.Get("SubnetCalc.grpBinary");
            lblBinaryIpLabel.Text = LocalizationHelper.Get("SubnetCalc.BinaryIP");
            lblBinaryMaskLabel.Text = LocalizationHelper.Get("SubnetCalc.BinaryMask");
            lblBinaryNetworkLabel.Text = LocalizationHelper.Get("SubnetCalc.BinaryNetwork");
            btnCopy.Text = LocalizationHelper.Get("SubnetCalc.btnCopy");
            btnUseInScan.Text = LocalizationHelper.Get("SubnetCalc.btnUseInScan");
        }

        private void BtnCalculate_Click(object? sender, EventArgs e)
        {
            var ipText = txtIp.Text.Trim();
            var cidrText = txtCidr.Text.Trim();

            if (!System.Net.IPAddress.TryParse(ipText, out var ip))
            {
                MessageBox.Show(LocalizationHelper.Get("SubnetCalc.InvalidIP"), LocalizationHelper.Get("SubnetCalc.Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(cidrText, out int prefix) || prefix < 0 || prefix > 32)
            {
                MessageBox.Show(LocalizationHelper.Get("SubnetCalc.InvalidCIDR"), LocalizationHelper.Get("SubnetCalc.Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte[] ipBytes = ip.GetAddressBytes();
            Array.Reverse(ipBytes);
            uint ipNum = BitConverter.ToUInt32(ipBytes, 0);
            uint mask = prefix == 0 ? 0 : ~((1u << (32 - prefix)) - 1);
            uint network = ipNum & mask;
            uint broadcast = network | ~mask;
            uint firstUsable = prefix >= 31 ? network : network + 1;
            uint lastUsable = prefix >= 31 ? broadcast : broadcast - 1;
            uint totalHosts = prefix >= 31 ? (uint)(broadcast - network + 1) : (broadcast - network - 1);
            if (prefix == 32) totalHosts = 1;
            if (prefix == 31) totalHosts = 2;

            string ipClass = GetIpClass(ipNum);
            bool isPrivate = IsPrivateIp(ipNum);

            lblNetwork.Text = UInt32ToIp(network);
            lblBroadcast.Text = UInt32ToIp(broadcast);
            lblFirstUsable.Text = UInt32ToIp(firstUsable);
            lblLastUsable.Text = UInt32ToIp(lastUsable);
            lblTotalHosts.Text = totalHosts.ToString("N0");
            lblMask.Text = UInt32ToIp(mask);
            lblWildcard.Text = UInt32ToIp(~mask);
            lblClass.Text = ipClass;
            lblPrivatePublic.Text = isPrivate ? LocalizationHelper.Get("SubnetCalc.Private") : LocalizationHelper.Get("SubnetCalc.Public");

            lblBinaryIp.Text = ToBinaryString(ipNum);
            lblBinaryMask.Text = ToBinaryString(mask);
            lblBinaryNetwork.Text = ToBinaryString(network);
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtIp.Clear();
            txtCidr.Clear();
            lblNetwork.Text = "-";
            lblBroadcast.Text = "-";
            lblFirstUsable.Text = "-";
            lblLastUsable.Text = "-";
            lblTotalHosts.Text = "-";
            lblMask.Text = "-";
            lblWildcard.Text = "-";
            lblClass.Text = "-";
            lblPrivatePublic.Text = "-";
            lblBinaryIp.Text = "-";
            lblBinaryMask.Text = "-";
            lblBinaryNetwork.Text = "-";
            txtIp.Focus();
        }

        private void BtnCopy_Click(object? sender, EventArgs e)
        {
            if (lblNetwork.Text == "-") return;

            var text = LocalizationHelper.Get("SubnetCalc.CopyText",
                lblNetwork.Text, txtCidr.Text,
                lblBroadcast.Text,
                lblFirstUsable.Text, lblLastUsable.Text,
                lblTotalHosts.Text,
                lblMask.Text,
                lblWildcard.Text);

            Clipboard.SetText(text);
            lblStatus.Text = LocalizationHelper.Get("SubnetCalc.CopiedToClipboard");
        }

        private void BtnUseInScan_Click(object? sender, EventArgs e)
        {
            if (lblNetwork.Text == "-") return;

            var prefix = int.Parse(txtCidr.Text);
            if (prefix >= 31)
            {
                MessageBox.Show(LocalizationHelper.Get("SubnetCalc.NetworkTooSmall"), LocalizationHelper.Get("SubnetCalc.Info"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            StartIp = lblFirstUsable.Text;
            EndIp = lblLastUsable.Text;
            DialogResult = DialogResult.OK;
            Close();
        }

        private static string UInt32ToIp(uint ip)
        {
            return $"{(ip >> 24) & 0xFF}.{(ip >> 16) & 0xFF}.{(ip >> 8) & 0xFF}.{ip & 0xFF}";
        }

        private static string ToBinaryString(uint value)
        {
            return Convert.ToString(value, 2).PadLeft(32, '0');
        }

        private string GetIpClass(uint ip)
        {
            byte first = (byte)((ip >> 24) & 0xFF);
            if (first < 128) return "A";
            if (first < 192) return "B";
            if (first < 224) return "C";
            if (first < 240) return LocalizationHelper.Get("SubnetCalc.ClassD");
            return LocalizationHelper.Get("SubnetCalc.ClassE");
        }

        private static bool IsPrivateIp(uint ip)
        {
            byte first = (byte)((ip >> 24) & 0xFF);
            byte second = (byte)((ip >> 16) & 0xFF);

            // 10.0.0.0/8
            if (first == 10) return true;
            // 172.16.0.0/12
            if (first == 172 && second >= 16 && second <= 31) return true;
            // 192.168.0.0/16
            if (first == 192 && second == 168) return true;
            // 127.0.0.0/8 (loopback)
            if (first == 127) return true;

            return false;
        }
    }
}
