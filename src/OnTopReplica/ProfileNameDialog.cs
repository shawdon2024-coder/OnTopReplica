using System;
using System.Drawing;
using System.Windows.Forms;

namespace OnTopReplica {

    class ProfileNameDialog : Form {

        readonly TextBox _nameTextBox;

        public ProfileNameDialog(string title, string label, string defaultName) {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(360, 112);

            var nameLabel = new Label {
                AutoSize = true,
                Text = label,
                Location = new Point(12, 14)
            };

            _nameTextBox = new TextBox {
                Location = new Point(12, 36),
                Size = new Size(336, 20),
                Text = defaultName ?? string.Empty
            };

            var okButton = new Button {
                Text = Strings.ButtonOk,
                DialogResult = DialogResult.OK,
                Location = new Point(192, 72),
                Size = new Size(75, 23)
            };
            okButton.Click += OkButton_Click;

            var cancelButton = new Button {
                Text = Strings.ButtonCancel,
                DialogResult = DialogResult.Cancel,
                Location = new Point(273, 72),
                Size = new Size(75, 23)
            };

            AcceptButton = okButton;
            CancelButton = cancelButton;

            Controls.Add(nameLabel);
            Controls.Add(_nameTextBox);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
        }

        private void OkButton_Click(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(ProfileName)) {
                DialogResult = DialogResult.None;
                _nameTextBox.Focus();
            }
        }

        public string ProfileName {
            get {
                return _nameTextBox.Text.Trim();
            }
        }

    }

}
