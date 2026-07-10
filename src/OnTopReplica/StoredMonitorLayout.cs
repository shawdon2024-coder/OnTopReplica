using System;
using System.Drawing;

namespace OnTopReplica {

    public class StoredMonitorLayout {

        public StoredMonitorLayout(Rectangle bounds, string name, string screenDeviceName) {
            Bounds = bounds;
            Name = name;
            ScreenDeviceName = screenDeviceName;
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

        public override string ToString() {
            return Name;
        }

    }

}
