using OnTopReplica.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WindowsFormsAero.Dwm;

namespace OnTopReplica.SidePanels {
    partial class AboutPanel : SidePanel {

        public AboutPanel() {
            InitializeComponent();

            //Display version number
            labelVersion.Text = string.Format(Strings.AboutVersion, Application.ProductVersion);
            ApplyEveStyle();
        }

        private void ApplyEveStyle() {
            BackColor = EveUiPalette.Background;
            ForeColor = EveUiPalette.Text;
            labelVersion.BackColor = EveUiPalette.Background;
            labelVersion.ForeColor = EveUiPalette.TextMuted;
            panelContents.BackColor = EveUiPalette.Background;
        }

        public override string Title {
            get {
                return Strings.AboutTitle;
            }
        }

        public override Padding GlassMargins {
            get {
                return Padding.Empty;
            }
        }

        public override bool UseEveStyle {
            get {
                return true;
            }
        }

        public override bool KeepOnTop {
            get {
                return false;
            }
        }

    }
}
