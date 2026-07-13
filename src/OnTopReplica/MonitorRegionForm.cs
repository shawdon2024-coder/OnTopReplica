using System;
using System.Drawing;
using System.Windows.Forms;
using OnTopReplica.SidePanels;

namespace OnTopReplica {

    class MonitorRegionForm : Form {

        readonly MonitorForm _monitorForm;
        readonly RegionPanel _regionPanel;
        bool _detached;

        public MonitorRegionForm(MonitorForm monitorForm) {
            _monitorForm = monitorForm;

            Text = Strings.MenuRegion;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            MaximizeBox = false;
            MinimizeBox = false;

            _regionPanel = new RegionPanel {
                Dock = DockStyle.Fill
            };
            _regionPanel.RequestClosing += RegionPanel_RequestClosing;
            Controls.Add(_regionPanel);

            ClientSize = _regionPanel.Size;
            MinimumSize = _regionPanel.MinimumSize;
            _regionPanel.Attach(_monitorForm);
        }

        public void ShowBesideMonitor() {
            var screen = Screen.FromControl(_monitorForm).WorkingArea;
            var location = new Point(_monitorForm.Right + 8, _monitorForm.Top);
            if (location.X + Width > screen.Right)
                location.X = _monitorForm.Left - Width - 8;
            if (location.X < screen.Left)
                location.X = screen.Left;
            if (location.Y + Height > screen.Bottom)
                location.Y = screen.Bottom - Height;

            Location = location;
            Show(_monitorForm);
        }

        protected override void OnFormClosed(FormClosedEventArgs e) {
            DetachRegionPanel();
            base.OnFormClosed(e);
        }

        private void RegionPanel_RequestClosing(object sender, EventArgs e) {
            Close();
        }

        private void DetachRegionPanel() {
            if (_detached)
                return;

            _detached = true;
            _regionPanel.RequestClosing -= RegionPanel_RequestClosing;
            _regionPanel.Detach();
        }
    }
}
