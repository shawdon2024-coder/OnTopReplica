using System;
using System.Drawing;

namespace OnTopReplica {

    public class StoredMonitorLayout {

        public StoredMonitorLayout(Rectangle bounds, string name, string screenDeviceName) {
            Bounds = bounds;
            Name = name;
            ScreenDeviceName = screenDeviceName;
        }

        public StoredMonitorLayout(Rectangle bounds, string name, string screenDeviceName, string monitorTitle) {
            Bounds = bounds;
            Name = name;
            ScreenDeviceName = screenDeviceName;
            MonitorTitle = monitorTitle;
        }

        public Rectangle Bounds {
            get;
            set;
        }

        public string Name {
            get;
            set;
        }

        public string ScreenDeviceName {
            get;
            set;
        }

        public string MonitorTitle {
            get;
            set;
        }

        public override string ToString() {
            return Name;
        }

    }

}
