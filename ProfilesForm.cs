using PSI_IP_Scanner.Models;
using PSI_IP_Scanner.Services;

namespace PSI_IP_Scanner
{
    public class ProfilesForm : Form
    {
        private readonly List<ScanProfile> _profiles;
        private ListView listView;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnClose;

        public ScanProfile? SelectedProfile { get; private set; }

        public ProfilesForm(List<ScanProfile> profiles)
        {
            _profiles = profiles;
            InitializeUI();
            Program.SetAppIcon(this);
            LoadList();
        }

        private void InitializeUI()
        {
            this.Text = LocalizationHelper.Get("Profiles.Title");
            this.Size = new Size(550, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var lblInfo = new Label
            {
                Text = LocalizationHelper.Get("Profiles.lblInfo"),
                Location = new Point(12, 12),
                AutoSize = true
            };

            listView = new ListView
            {
                Location = new Point(12, 35),
                Size = new Size(510, 280),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            listView.Columns.Add(LocalizationHelper.Get("Profiles.ColName"), 140);
            listView.Columns.Add(LocalizationHelper.Get("Profiles.ColIPRange"), 130);
            listView.Columns.Add(LocalizationHelper.Get("Profiles.ColPorts"), 120);
            listView.Columns.Add(LocalizationHelper.Get("Profiles.ColSettings"), 100);
            listView.DoubleClick += (s, e) => LoadSelected();

            btnLoad = new Button
            {
                Text = LocalizationHelper.Get("Profiles.btnLoad"),
                Location = new Point(12, 325),
                Size = new Size(80, 28),
                Enabled = false
            };
            btnLoad.Click += (s, e) => LoadSelected();

            btnAdd = new Button
            {
                Text = LocalizationHelper.Get("Profiles.btnAdd"),
                Location = new Point(100, 325),
                Size = new Size(100, 28)
            };
            btnAdd.Click += (s, e) => SaveCurrent();

            btnRemove = new Button
            {
                Text = LocalizationHelper.Get("Profiles.btnRemove"),
                Location = new Point(210, 325),
                Size = new Size(80, 28),
                Enabled = false
            };
            btnRemove.Click += (s, e) => RemoveSelected();

            btnClose = new Button
            {
                Text = LocalizationHelper.Get("Profiles.btnClose"),
                Location = new Point(430, 325),
                Size = new Size(90, 28),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.AddRange(new Control[] { lblInfo, listView, btnLoad, btnAdd, btnRemove, btnClose });
            this.CancelButton = btnClose;

            listView.SelectedIndexChanged += (s, e) =>
            {
                bool hasSelection = listView.SelectedItems.Count > 0;
                btnLoad.Enabled = hasSelection;
                btnRemove.Enabled = hasSelection;
            };
        }

        private void LoadList()
        {
            listView.Items.Clear();
            foreach (var p in _profiles.OrderByDescending(p => p.Created))
            {
                var item = new ListViewItem(p.Name);
                item.SubItems.Add($"{p.StartIp} - {p.EndIp}");
                item.SubItems.Add(Truncate(p.Ports, 30));
                item.SubItems.Add($"T:{p.Threads} P:{p.PingCount}");
                item.Tag = p;
                listView.Items.Add(item);
            }
        }

        private string Truncate(string text, int maxLen)
        {
            return text.Length > maxLen ? text[..maxLen] + "..." : text;
        }

        private void LoadSelected()
        {
            if (listView.SelectedItems.Count > 0)
            {
                SelectedProfile = listView.SelectedItems[0].Tag as ScanProfile;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void SaveCurrent()
        {
            using var inputForm = new Form
            {
                Text = LocalizationHelper.Get("Profiles.SaveTitle"),
                Size = new Size(350, 130),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lbl = new Label { Text = LocalizationHelper.Get("Profiles.lblProfileName"), Location = new Point(12, 15), AutoSize = true };
            var txtName = new TextBox { Location = new Point(100, 12), Size = new Size(220, 25) };

            var btnOK = new Button
            {
                Text = LocalizationHelper.Get("Profiles.btnOK"),
                Location = new Point(140, 55),
                Size = new Size(80, 28),
                DialogResult = DialogResult.OK
            };

            var btnCancel = new Button
            {
                Text = LocalizationHelper.Get("Profiles.btnCancel"),
                Location = new Point(230, 55),
                Size = new Size(80, 28),
                DialogResult = DialogResult.Cancel
            };

            inputForm.Controls.AddRange(new Control[] { lbl, txtName, btnOK, btnCancel });
            inputForm.AcceptButton = btnOK;
            inputForm.CancelButton = btnCancel;

            if (inputForm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(txtName.Text))
            {
                this.Tag = txtName.Text.Trim();
                this.DialogResult = DialogResult.Yes;
                this.Close();
            }
        }

        private void RemoveSelected()
        {
            if (listView.SelectedItems.Count > 0)
            {
                var profile = listView.SelectedItems[0].Tag as ScanProfile;
                if (profile != null)
                {
                    var result = MessageBox.Show(
                        LocalizationHelper.Get("Profiles.ConfirmDeleteMsg", profile.Name),
                        LocalizationHelper.Get("Profiles.ConfirmDelete"),
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        _profiles.Remove(profile);
                        LoadList();
                    }
                }
            }
        }
    }
}
