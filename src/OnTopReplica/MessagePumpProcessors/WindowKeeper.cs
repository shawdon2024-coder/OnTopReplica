using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using OnTopReplica.Native;

namespace OnTopReplica.MessagePumpProcessors {
    
    /// <summary>
    /// Listens for shell events and closes the thumbnail if a cloned window is destroyed.
    /// </summary>
    class WindowKeeper : BaseMessagePumpProcessor {

        public override bool Process(ref Message msg) {
            if (msg.Msg == HookMethods.WM_SHELLHOOKMESSAGE) {
                int hookCode = msg.WParam.ToInt32();

                if (hookCode == HookMethods.HSHELL_WINDOWDESTROYED) {
                    IntPtr destroyedHandle = msg.LParam;
                    Form.HandleTargetWindowDestroyed(destroyedHandle);
                }
            }

            return false;
        }

        protected override void Shutdown() {
            
        }
    }

}
