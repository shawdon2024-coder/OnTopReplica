using System;

namespace OnTopReplica {

    class WindowSelection : EventArgs {

        public WindowSelection(WindowHandle handle, ThumbnailRegion region) {
            Handle = handle;
            Region = region;
        }

        public WindowHandle Handle { get; private set; }

        public ThumbnailRegion Region { get; private set; }

    }

}
