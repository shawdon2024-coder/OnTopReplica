using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using OnTopReplica.Update;
using System.Diagnostics;
using WindowsFormsAero.TaskDialog;
using System.IO;
using WindowsFormsAero;

namespace OnTopReplica.SidePanels {
    public partial class AboutPanelContents : UserControl {

        EventHandler<UpdateCheckCompletedEventArgs> _updateHandler;

        public AboutPanelContents() {
            InitializeComponent();

            LocalizePanel();
            ConfigureCurrentVersionPresentation();
            ApplyEveStyle();

            this.FixDefaultFont();
        }

        private void LocalizePanel() {
            lblSlogan.Text = Strings.AboutSlogan;
            linkAuthor.Internationalize(Strings.AboutAuthor, Strings.AboutAuthorContent);
            labeledDivider1.Text = Strings.AboutDividerUpdates;
            lblUpdateDisclaimer.Text = Strings.AboutUpdatesDisclaimer;
            buttonUpdate.Text = Strings.AboutUpdatesCheckNow;
            labeledDivider2.Text = Strings.AboutDividerCredits;
            linkCredits.Internationalize(Strings.AboutCreditsSources, Strings.AboutCreditsSourcesContent);
            labelTranslators.Text = string.Format(Strings.AboutTranslators, Strings.AboutTranslatorsContent);
            labeledDivider3.Text = Strings.AboutDividerLicense;
            linkLicense.Internationalize(Strings.AboutLicense, Strings.AboutLicenseContent);
            labeledDivider4.Text = Strings.AboutDividerContribute;
            linkContribute.Internationalize(Strings.AboutContribute, Strings.AboutContributeContent);
        }

        private void ConfigureCurrentVersionPresentation() {
            linkAuthor.Links.Clear();
            linkAuthor.TabStop = false;

            linkHomepage.Visible = false;
            progressUpdate.Visible = false;
            buttonUpdate.Visible = false;
            labeledDivider4.Visible = false;
            linkContribute.Visible = false;
        }

        private void ApplyEveStyle() {
            BackColor = EveUiPalette.Background;
            ForeColor = EveUiPalette.Text;

            lblSlogan.ForeColor = EveUiPalette.TextBright;
            lblUpdateDisclaimer.ForeColor = EveUiPalette.Text;
            labelTranslators.ForeColor = EveUiPalette.TextMuted;
            pictureBox1.BackColor = Color.Transparent;

            StyleDivider(labeledDivider1);
            StyleDivider(labeledDivider2);
            StyleDivider(labeledDivider3);
            StyleDivider(labeledDivider4);

            StyleLink(linkAuthor);
            StyleLink(linkHomepage);
            StyleLink(linkCredits);
            StyleLink(linkLicense);
            StyleLink(linkContribute);
            linkAuthor.ForeColor = EveUiPalette.Text;
        }

        private static void StyleDivider(WindowsFormsAero.LabeledDivider divider) {
            divider.BackColor = EveUiPalette.Background;
            divider.ForeColor = EveUiPalette.TextBright;
            divider.DividerColor = EveUiPalette.Border;
        }

        private static void StyleLink(LinkLabel link) {
            link.BackColor = Color.Transparent;
            link.ForeColor = EveUiPalette.Text;
            link.LinkColor = EveUiPalette.Accent;
            link.ActiveLinkColor = EveUiPalette.TextBright;
            link.VisitedLinkColor = EveUiPalette.Accent;
        }

        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);

            if (!DesignMode) {
                //Updating
                _updateHandler = new EventHandler<UpdateCheckCompletedEventArgs>(UpdateCheckCompleted);
                Program.Update.UpdateCheckCompleted += _updateHandler;
            }
        }

        protected override void OnHandleDestroyed(EventArgs e) {
            base.OnHandleDestroyed(e);

            if (!DesignMode) {
                Program.Update.UpdateCheckCompleted -= _updateHandler;
            }
        }

        private void LinkHomepage_clicked(object sender, LinkLabelLinkClickedEventArgs e) {
            Shell.Execute(AppStrings.ApplicationWebsite);
        }

        private void LinkAuthor_clicked(object sender, LinkLabelLinkClickedEventArgs e) {
            Shell.Execute(AppStrings.AuthorWebsite);
        }

        private void LinkCredits_click(object sender, LinkLabelLinkClickedEventArgs e) {
            var exeDir = Path.GetDirectoryName(Application.ExecutablePath);
            var filePath = Path.Combine(exeDir, "CREDITS.txt");

            Shell.Execute(filePath);
        }

        void UpdateButton_click(object sender, System.EventArgs e) {
            progressUpdate.Visible = true;

            Program.Update.CheckForUpdate();
        }

        void UpdateCheckCompleted(object sender, UpdateCheckCompletedEventArgs e) {
            this.Invoke(new Action(() => {
                if (!e.Success || e.Information == null) {
                    //TODO
                    MessageBox.Show("Failed to download update info.");
                }
                else if (!e.Information.IsNewVersionAvailable) {
                    Program.Update.DisplayInfo();
                }

                progressUpdate.Visible = false;
            }));
        }

        private void LinkLicense_click(object sender, LinkLabelLinkClickedEventArgs e) {
            Shell.Execute(AppStrings.MsRlLicenseLink);
        }

        private void LinkContribute_clicked(object sender, LinkLabelLinkClickedEventArgs e) {
            Shell.Execute(AppStrings.LatestCommitsLink);
        }
    }
}
