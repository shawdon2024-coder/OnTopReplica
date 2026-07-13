using System;
using System.Windows.Forms;
using OnTopReplica.Native;
using WindowsFormsAero.Dwm;

namespace OnTopReplica.Platforms {

    class WindowsSeven : WindowsVista {

        NotificationIcon _icon;

        public override void PreHandleFormInit() {
            //Set Application ID
            WindowsSevenMethods.SetCurrentProcessExplicitAppUserModelID("LorenzCunoKlopfenstein.OnTopReplica.MainForm");
        }

        public override void PostHandleFormInit(MainForm form) {
            DwmManager.SetWindowFlip3dPolicy(form, WindowsFormsAero.Flip3DPolicy.ExcludeAbove);
            form.ShowInTaskbar = true;
            DwmManager.SetExcludeFromPeek(form, true);
            DwmManager.SetDisallowPeek(form, true);
        }

        public override void OnFormShown(MainForm form) {
            if (_icon == null) {
                _icon = new NotificationIcon(form);
            }
        }

        public override void CloseForm(MainForm form) {
            if (_icon != null) {
                _icon.Dispose();
                _icon = null;
            }
        }

        public override void HideForm(MainForm form) {
            form.Hide();
        }

        public override bool IsHidden(MainForm form) {
            return !form.Visible;
        }

        public override void RestoreForm(MainForm form) {
            if (!form.Visible) {
                form.Show();
            }
        }

    }

}
