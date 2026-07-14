using PSI_IP_Scanner.Services;

namespace PSI_IP_Scanner
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            Program.SetAppIcon(this);
            ApplyTexts();
        }

        private void ApplyTexts()
        {
            this.Text = LocalizationHelper.Get("About.WindowTitle");
            lblTitle.Text = LocalizationHelper.Get("About.Title");
            lblVersion.Text = LocalizationHelper.Get("About.Version");
            lblDescription.Text = LocalizationHelper.Get("About.Description");
            lblCopyright.Text = LocalizationHelper.Get("About.Copyright");
            btnClose.Text = LocalizationHelper.Get("About.btnClose");
        }
    }
}
