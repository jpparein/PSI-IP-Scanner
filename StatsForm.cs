using PSI_IP_Scanner.Models;
using PSI_IP_Scanner.Services;

namespace PSI_IP_Scanner
{
    public class StatsForm : Form
    {
        public StatsForm(ScanStats stats)
        {
            InitializeUI(stats);
            Program.SetAppIcon(this);
        }

        private void InitializeUI(ScanStats stats)
        {
            this.Text = LocalizationHelper.Get("Stats.WindowTitle");
            this.Size = new Size(380, 340);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16)
            };

            var titleLabel = new Label
            {
                Text = LocalizationHelper.Get("Stats.WindowTitle"),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(16, 12),
                AutoSize = true
            };

            string na = LocalizationHelper.Get("Stats.NA");

            int y = 50;
            int labelX = 16;
            int valueX = 180;

            var statsData = new (string Label, string Value)[]
            {
                (LocalizationHelper.Get("Stats.lblTotalScanned"), stats.TotalScanned.ToString("N0")),
                (LocalizationHelper.Get("Stats.lblAliveHosts"), stats.AliveHosts.ToString("N0")),
                (LocalizationHelper.Get("Stats.lblDeadHosts"), stats.DeadHosts.ToString("N0")),
                (LocalizationHelper.Get("Stats.lblHostsWithPorts"), stats.HostsWithOpenPorts.ToString("N0")),
                (LocalizationHelper.Get("Stats.lblTotalOpenPorts"), stats.TotalOpenPorts.ToString("N0")),
                (LocalizationHelper.Get("Stats.lblAvgPing"), $"{stats.AvgPingTime:F1} ms"),
                (LocalizationHelper.Get("Stats.lblMinPing"), stats.MinPingTime == int.MaxValue ? na : $"{stats.MinPingTime} ms"),
                (LocalizationHelper.Get("Stats.lblMaxPing"), stats.MaxPingTime == 0 ? na : $"{stats.MaxPingTime} ms"),
                (LocalizationHelper.Get("Stats.lblDuration"), stats.Duration.TotalSeconds < 60 ? $"{stats.Duration.TotalSeconds:F1}s" : $"{stats.Duration.TotalMinutes:F1} min"),
                (LocalizationHelper.Get("Stats.lblStartTime"), stats.StartTime.ToString("HH:mm:ss")),
                (LocalizationHelper.Get("Stats.lblEndTime"), stats.EndTime.ToString("HH:mm:ss")),
            };

            foreach (var (label, value) in statsData)
            {
                var lbl = new Label
                {
                    Text = label,
                    Location = new Point(labelX, y),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F)
                };

                var val = new Label
                {
                    Text = value,
                    Location = new Point(valueX, y),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };

                panel.Controls.Add(lbl);
                panel.Controls.Add(val);
                y += 22;
            }

            var btnClose = new Button
            {
                Text = LocalizationHelper.Get("Stats.btnClose"),
                Location = new Point(270, 245),
                Size = new Size(80, 28),
                DialogResult = DialogResult.OK
            };

            panel.Controls.Add(titleLabel);
            panel.Controls.Add(btnClose);
            this.Controls.Add(panel);
        }
    }
}
