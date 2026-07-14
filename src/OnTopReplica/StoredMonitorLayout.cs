using System;
using System.Drawing;

namespace OnTopReplica {

    public class StoredMonitorLayout {

        public StoredMonitorLayout(Rectangle bounds, string name, string screenDeviceName)
            : this(bounds, name, screenDeviceName, string.Empty, false) {
        }

        public StoredMonitorLayout(Rectangle bounds, string name, string screenDeviceName, string monitorTitle)
            : this(bounds, name, screenDeviceName, monitorTitle, false) {
        }

        public StoredMonitorLayout(
            Rectangle bounds,
            string name,
            string screenDeviceName,
            string monitorTitle,
            bool positionLocked) {

            Bounds = bounds;
            Name = name;
            ScreenDeviceName = screenDeviceName;
            MonitorTitle = monitorTitle;
            PositionLocked = positionLocked;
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

        public bool PositionLocked {
            get;
            set;
        }

        public override string ToString() {
            return Name;
        }

    }

}
