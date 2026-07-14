using PSI_IP_Scanner.Models;
using PSI_IP_Scanner.Services;

namespace PSI_IP_Scanner
{
    public class FavoritesForm : Form
    {
        private readonly List<FavoriteScan> _favorites;
        private ListView listView;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnClose;
        private Label lblInfo;

        public FavoriteScan? SelectedFavorite { get; private set; }

        public FavoritesForm(List<FavoriteScan> favorites)
        {
            _favorites = favorites;
            InitializeUI();
            Program.SetAppIcon(this);
            LoadList();
        }

        private void InitializeUI()
        {
            this.Text = LocalizationHelper.Get("Favorites.Title");
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblInfo = new Label
            {
                Text = LocalizationHelper.Get("Favorites.lblInfo"),
                Location = new Point(12, 12),
                AutoSize = true
            };

            listView = new ListView
            {
                Location = new Point(12, 35),
                Size = new Size(460, 250),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            listView.Columns.Add(LocalizationHelper.Get("Favorites.ColName"), 150);
            listView.Columns.Add(LocalizationHelper.Get("Favorites.ColIPRange"), 150);
            listView.Columns.Add(LocalizationHelper.Get("Favorites.ColPorts"), 130);
            listView.DoubleClick += (s, e) => LoadSelected();

            btnLoad = new Button
            {
                Text = LocalizationHelper.Get("Favorites.btnLoad"),
                Location = new Point(12, 295),
                Size = new Size(80, 28),
                Enabled = false
            };
            btnLoad.Click += (s, e) => LoadSelected();

            btnAdd = new Button
            {
                Text = LocalizationHelper.Get("Favorites.btnAdd"),
                Location = new Point(100, 295),
                Size = new Size(90, 28)
            };
            btnAdd.Click += (s, e) => AddCurrent();

            btnRemove = new Button
            {
                Text = LocalizationHelper.Get("Favorites.btnRemove"),
                Location = new Point(200, 295),
                Size = new Size(80, 28),
                Enabled = false
            };
            btnRemove.Click += (s, e) => RemoveSelected();

            btnClose = new Button
            {
                Text = LocalizationHelper.Get("Favorites.btnClose"),
                Location = new Point(392, 295),
                Size = new Size(80, 28),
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
            foreach (var fav in _favorites)
            {
                var item = new ListViewItem(fav.Name);
                item.SubItems.Add($"{fav.StartIp} - {fav.EndIp}");
                item.SubItems.Add(fav.Ports);
                item.Tag = fav;
                listView.Items.Add(item);
            }
        }

        private void LoadSelected()
        {
            if (listView.SelectedItems.Count > 0)
            {
                SelectedFavorite = listView.SelectedItems[0].Tag as FavoriteScan;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void AddCurrent()
        {
            this.Tag = "ADD";
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void RemoveSelected()
        {
            if (listView.SelectedItems.Count > 0)
            {
                var fav = listView.SelectedItems[0].Tag as FavoriteScan;
                if (fav != null)
                {
                    var result = MessageBox.Show(
                        LocalizationHelper.Get("Favorites.ConfirmRemoveMsg", fav.Name),
                        LocalizationHelper.Get("Favorites.ConfirmRemove"),
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        _favorites.Remove(fav);
                        LoadList();
                    }
                }
            }
        }
    }
}
