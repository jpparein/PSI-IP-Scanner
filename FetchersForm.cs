using PSI_IP_Scanner.Services;

namespace PSI_IP_Scanner
{
    public class FetchersForm : Form
    {
        private readonly FetchersService _service;
        private ListBox lstAvailable;
        private ListBox lstSelected;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnUp;
        private Button btnDown;
        private Button btnOK;
        private Button btnCancel;
        private Label lblAvailable;
        private Label lblSelected;
        private Label lblHint;
        private Panel pnlDescription;
        private Label lblDescription;

        public List<FetcherInfo> ResultFetchers { get; private set; }

        public FetchersForm(FetchersService service)
        {
            _service = service;
            ResultFetchers = new List<FetcherInfo>();
            InitializeUI();
            Program.SetAppIcon(this);
            LoadFetchers();
        }

        private void InitializeUI()
        {
            this.Text = LocalizationHelper.Get("Fetchers.Title");
            this.ClientSize = new Size(720, 530);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblAvailable = new Label
            {
                Text = LocalizationHelper.Get("Fetchers.lblAvailable"),
                Location = new Point(12, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            lstAvailable = new ListBox
            {
                Location = new Point(12, 32),
                Size = new Size(310, 300),
                SelectionMode = SelectionMode.MultiExtended,
                Font = new Font("Segoe UI", 9F)
            };
            lstAvailable.SelectedIndexChanged += LstAvailable_SelectedIndexChanged;

            lblSelected = new Label
            {
                Text = LocalizationHelper.Get("Fetchers.lblSelected"),
                Location = new Point(368, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            lstSelected = new ListBox
            {
                Location = new Point(388, 32),
                Size = new Size(320, 300),
                SelectionMode = SelectionMode.MultiExtended,
                Font = new Font("Segoe UI", 9F)
            };
            lstSelected.SelectedIndexChanged += LstSelected_SelectedIndexChanged;

            btnAdd = new Button
            {
                Text = LocalizationHelper.Get("Fetchers.btnAdd"),
                Location = new Point(330, 110),
                Size = new Size(50, 30)
            };
            btnAdd.Click += (s, e) => MoveAvailableToSelected();

            btnRemove = new Button
            {
                Text = LocalizationHelper.Get("Fetchers.btnRemove"),
                Location = new Point(330, 150),
                Size = new Size(50, 30)
            };
            btnRemove.Click += (s, e) => MoveSelectedToAvailable();

            btnUp = new Button
            {
                Text = LocalizationHelper.Get("Fetchers.btnUp"),
                Location = new Point(330, 220),
                Size = new Size(50, 30)
            };
            btnUp.Click += (s, e) => MoveUp();

            btnDown = new Button
            {
                Text = LocalizationHelper.Get("Fetchers.btnDown"),
                Location = new Point(330, 260),
                Size = new Size(50, 30)
            };
            btnDown.Click += (s, e) => MoveDown();

            pnlDescription = new Panel
            {
                Location = new Point(12, 340),
                Size = new Size(696, 80),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = SystemColors.Info
            };

            lblDescription = new Label
            {
                Text = LocalizationHelper.Get("Fetchers.lblDescInitial"),
                Location = new Point(8, 8),
                Size = new Size(630, 65),
                Font = new Font("Segoe UI", 9F),
                ForeColor = SystemColors.ControlText
            };
            pnlDescription.Controls.Add(lblDescription);

            lblHint = new Label
            {
                Text = LocalizationHelper.Get("Fetchers.lblHint"),
                Location = new Point(12, 465),
                AutoSize = true,
                ForeColor = SystemColors.ControlDarkDark,
                Font = new Font("Segoe UI", 8F)
            };

            btnOK = new Button
            {
                Text = LocalizationHelper.Get("Fetchers.btnOK"),
                Location = new Point(538, 488),
                Size = new Size(80, 28),
                DialogResult = DialogResult.OK
            };
            btnOK.Click += (s, e) => SaveResult();

            btnCancel = new Button
            {
                Text = LocalizationHelper.Get("Fetchers.btnCancel"),
                Location = new Point(628, 488),
                Size = new Size(80, 28),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.AddRange(new Control[] {
                lblAvailable, lstAvailable, lblSelected, lstSelected,
                btnAdd, btnRemove, btnUp, btnDown,
                pnlDescription, lblHint, btnOK, btnCancel
            });
            this.CancelButton = btnCancel;
        }

        private void LstAvailable_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstAvailable.SelectedItem is FetcherInfo item)
            {
                lblDescription.Text = LocalizationHelper.Get("Fetchers.ColAddDesc", item.Name, item.Description);
                lblDescription.ForeColor = SystemColors.ControlText;
            }
        }

        private void LstSelected_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstSelected.SelectedItem is FetcherInfo item)
            {
                int pos = lstSelected.SelectedIndex + 1;
                lblDescription.Text = LocalizationHelper.Get("Fetchers.ColPosDesc", item.Name, item.Description, pos, lstSelected.Items.Count);
                lblDescription.ForeColor = SystemColors.ControlText;
            }
        }

        private void LoadFetchers()
        {
            var all = _service.AvailableFetchers;
            var selected = _service.GetAll();

            lstAvailable.Items.Clear();
            lstSelected.Items.Clear();

            foreach (var f in all)
            {
                if (!selected.Any(s => s.Name == f.Name))
                    lstAvailable.Items.Add(f);
            }

            foreach (var s in selected)
            {
                lstSelected.Items.Add(s);
            }
        }

        private void MoveAvailableToSelected()
        {
            var toMove = lstAvailable.SelectedItems.Cast<FetcherInfo>().ToList();
            foreach (var item in toMove)
            {
                lstAvailable.Items.Remove(item);
                lstSelected.Items.Add(item);
            }
        }

        private void MoveSelectedToAvailable()
        {
            var toMove = lstSelected.SelectedItems.Cast<FetcherInfo>().ToList();
            foreach (var item in toMove)
            {
                lstSelected.Items.Remove(item);
                lstAvailable.Items.Add(item);
            }
        }

        private void MoveUp()
        {
            if (lstSelected.SelectedIndex > 0)
            {
                int idx = lstSelected.SelectedIndex;
                var item = lstSelected.Items[idx] as FetcherInfo;
                lstSelected.Items.RemoveAt(idx);
                lstSelected.Items.Insert(idx - 1, item);
                lstSelected.SelectedIndex = idx - 1;
            }
        }

        private void MoveDown()
        {
            if (lstSelected.SelectedIndex >= 0 && lstSelected.SelectedIndex < lstSelected.Items.Count - 1)
            {
                int idx = lstSelected.SelectedIndex;
                var item = lstSelected.Items[idx] as FetcherInfo;
                lstSelected.Items.RemoveAt(idx);
                lstSelected.Items.Insert(idx + 1, item);
                lstSelected.SelectedIndex = idx + 1;
            }
        }

        private void SaveResult()
        {
            ResultFetchers = lstSelected.Items.Cast<FetcherInfo>().ToList();
            _service.SetFetchers(ResultFetchers);
        }
    }
}
