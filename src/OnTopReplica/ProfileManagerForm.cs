using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace OnTopReplica {

    class ProfileManagerForm : Form {

        readonly IList _profiles;
        readonly Action<object, string> _renameProfile;
        readonly Action _saveProfiles;
        readonly ListBox _profileList;
        readonly Button _renameButton;
        readonly Button _deleteButton;

        public ProfileManagerForm(string title, IList profiles, Action<object, string> renameProfile, Action saveProfiles) {
            Text = title;
            _profiles = profiles;
            _renameProfile = renameProfile;
            _saveProfiles = saveProfiles;

            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(420, 280);

            _profileList = new ListBox {
                Location = new Point(12, 12),
                Size = new Size(396, 186),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            _profileList.SelectedIndexChanged += ProfileList_SelectedIndexChanged;

            _renameButton = new Button {
                Text = Strings.ProfileManagerRename,
                Location = new Point(171, 212),
                Size = new Size(75, 23),
                Enabled = false
            };
            _renameButton.Click += RenameButton_Click;

            _deleteButton = new Button {
                Text = Strings.ProfileManagerDelete,
                Location = new Point(252, 212),
                Size = new Size(75, 23),
                Enabled = false
            };
            _deleteButton.Click += DeleteButton_Click;

            var closeButton = new Button {
                Text = Strings.MenuClose,
                DialogResult = DialogResult.OK,
                Location = new Point(333, 212),
                Size = new Size(75, 23)
            };

            AcceptButton = closeButton;
            CancelButton = closeButton;

            Controls.Add(_profileList);
            Controls.Add(_renameButton);
            Controls.Add(_deleteButton);
            Controls.Add(closeButton);

            RefreshProfileList(-1);
        }

        private void ProfileList_SelectedIndexChanged(object sender, EventArgs e) {
            bool hasSelection = (_profileList.SelectedIndex >= 0);
            _renameButton.Enabled = hasSelection;
            _deleteButton.Enabled = hasSelection;
        }

        private void RenameButton_Click(object sender, EventArgs e) {
            if (_profileList.SelectedIndex < 0)
                return;

            object profile = _profiles[_profileList.SelectedIndex];
            using (var dialog = new ProfileNameDialog(Text, Strings.ProfileManagerNameLabel, profile.ToString())) {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                _renameProfile(profile, dialog.ProfileName);
                _saveProfiles();
                RefreshProfileList(_profileList.SelectedIndex);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e) {
            if (_profileList.SelectedIndex < 0)
                return;

            int selectedIndex = _profileList.SelectedIndex;
            _profiles.RemoveAt(selectedIndex);
            _saveProfiles();
            RefreshProfileList(Math.Min(selectedIndex, _profiles.Count - 1));
        }

        private void RefreshProfileList(int selectedIndex) {
            _profileList.Items.Clear();
            foreach (object profile in _profiles) {
                _profileList.Items.Add(profile);
            }

            if (selectedIndex >= 0 && selectedIndex < _profileList.Items.Count)
                _profileList.SelectedIndex = selectedIndex;
        }

    }

}
