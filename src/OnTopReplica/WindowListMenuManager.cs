using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using OnTopReplica.WindowSeekers;
using OnTopReplica.Properties;

namespace OnTopReplica {
    /// <summary>
    /// Manages the window list displayed when allowing the user to select a window to clone.
    /// </summary>
    class WindowListMenuManager {

        const int MaxWindowTitleLength = 55;
        static readonly string[] InputExperienceWindowTitles = {
            "Windows 输入体验",
            "Windows Input Experience"
        };

        readonly Form _owner;
        readonly ContextMenuStrip _windowsMenu;
        readonly Func<WindowHandle> _currentSelectionProvider;
        bool _menuPrepared;

        public WindowListMenuManager(Form owner, ContextMenuStrip windowsMenu, Func<WindowHandle> currentSelectionProvider) {
            _owner = owner;
            _windowsMenu = windowsMenu;
            _currentSelectionProvider = currentSelectionProvider;
            _windowsMenu.ShowImageMargin = false;

            WindowSeeker = new TaskWindowSeeker() {
                OwnerHandle = owner.Handle,
                SkipNotVisibleWindows = true
            };

            //Bind events
            windowsMenu.Opening += new System.ComponentModel.CancelEventHandler(WindowsMenu_opening);
        }

        void WindowsMenu_opening(object sender, System.ComponentModel.CancelEventArgs e) {
            if (_menuPrepared) {
                _menuPrepared = false;
                return;
            }

            RefreshMenu();
        }

        public void PrepareMenu() {
            RefreshMenu();
            _menuPrepared = true;
        }

        private void RefreshMenu() {
            WindowSeeker.Refresh();
            PopulateMenu((_currentSelectionProvider != null) ? _currentSelectionProvider() : null);
        }

        /// <summary>
        /// Populates the menu with windows from the window seeker instance.
        /// </summary>
        /// <param name="currentSelection">Handle of the currently selected window or null if none selected.</param>
        private void PopulateMenu(WindowHandle currentSelection) {
            var regions = GetStoredRegions();

            _windowsMenu.Items.Clear();

            //"None" selection
            var nullTsi = new ToolStripMenuItem(Strings.MenuWindowsNone);
            nullTsi.Tag = null;
            nullTsi.Click += MenuWindowClickHandler;
            nullTsi.Checked = (currentSelection == null);
            _windowsMenu.Items.Add(nullTsi);

            //Add an item for each window
            foreach (WindowHandle h in WindowSeeker.Windows) {
                if (IsFilteredSystemWindow(h))
                    continue;

                var tsi = new ToolStripMenuItem();

                //Window title
                if (h.Title.Length > MaxWindowTitleLength) {
                    tsi.Text = h.Title.Substring(0, MaxWindowTitleLength) + "...";
                    tsi.ToolTipText = h.Title;
                }
                else
                    tsi.Text = h.Title;

                var dropDown = tsi.DropDown as ToolStripDropDownMenu;
                if (dropDown != null)
                    dropDown.ShowImageMargin = false;

                //Check if this is the currently displayed window
                tsi.Checked = h.Equals(currentSelection);

                //Click handler
                tsi.Tag = h;
                tsi.Click += MenuWindowClickHandler;

                PopulateRegionsDropdown(tsi, h, regions);

                _windowsMenu.Items.Add(tsi);
            }
        }

        private void PopulateRegionsDropdown(ToolStripMenuItem parent, WindowHandle parentHandle, StoredRegion[] regions) {
            parent.DropDownItems.Clear();
            
            //No region
            var nullRegionItem = new ToolStripMenuItem(Strings.MenuWindowsWholeRegion);
            nullRegionItem.Tag = parentHandle;
            nullRegionItem.Click += MenuWindowClickHandler;
            parent.DropDownItems.Add(nullRegionItem);

            //Video detector
            /*var detectorItem = new ToolStripMenuItem("Autodetect plugin");
            detectorItem.Tag = parentHandle;
            detectorItem.Click += MenuVideoCropperClickHandler;
            parent.DropDownItems.Add(detectorItem);*/

            if (regions != null && regions.Length > 0) {
                parent.DropDownItems.Add(new ToolStripSeparator());

                foreach (StoredRegion region in regions) {
                    var regionItem = new ToolStripMenuItem(region.Name);
                    regionItem.Tag = new Tuple<WindowHandle, StoredRegion>(parentHandle, region);
                    regionItem.Click += MenuRegionWindowClickHandler;

                    parent.DropDownItems.Add(regionItem);
                }
            }

            parent.DropDownItems.Add(new ToolStripSeparator());
            parent.DropDownItems.Add(new ToolStripMenuItem(Strings.MenuManageRegions, null, MenuManageRegionsClickHandler));
        }

        private bool IsFilteredSystemWindow(WindowHandle handle) {
            string title = (handle.Title ?? string.Empty).Trim();
            foreach (string systemTitle in InputExperienceWindowTitles) {
                if (string.Equals(title, systemTitle, StringComparison.CurrentCultureIgnoreCase))
                    return true;
            }

            if (!string.Equals(handle.Class, "ApplicationFrameWindow", StringComparison.OrdinalIgnoreCase))
                return false;

            return string.Equals(title, "设置", StringComparison.CurrentCultureIgnoreCase) ||
                   string.Equals(title, "Settings", StringComparison.CurrentCultureIgnoreCase);
        }

        private void MenuWindowClickHandler(object sender, EventArgs args) {
            CommonClickHandler();

            var tsi = (ToolStripMenuItem)sender;
            RaiseWindowSelected((WindowHandle)tsi.Tag, null);
        }

        private void MenuRegionWindowClickHandler(object sender, EventArgs args) {
            CommonClickHandler();

            var tsi = (ToolStripMenuItem)sender;
            var tuple = (Tuple<WindowHandle, StoredRegion>)tsi.Tag;
            RaiseWindowSelected(tuple.Item1,
                (tuple.Item2 != null) ? (ThumbnailRegion)tuple.Item2.Region : null);
        }

        private void MenuManageRegionsClickHandler(object sender, EventArgs args) {
            CommonClickHandler();

            if (Settings.Default.SavedRegions == null)
                Settings.Default.SavedRegions = new StoredRegionArray();

            using (var form = new ProfileManagerForm(
                Strings.MenuManageRegions,
                Settings.Default.SavedRegions,
                (profile, name) => ((StoredRegion)profile).Name = name,
                () => Settings.Default.Save())) {

                form.ShowDialog(_owner);
            }
        }

        /*PluginRegionLocator _pluginRegionLocator = null;

        private void MenuVideoCropperClickHandler(object sender, EventArgs args){
            CommonClickHandler();

            var tsi = (ToolStripMenuItem)sender;
            var handle = (WindowHandle)tsi.Tag;

            if (_pluginRegionLocator == null)
                _pluginRegionLocator = new PluginRegionLocator();

            var detectedRegion = _pluginRegionLocator.LocatePluginRegion(handle);
            _owner.SetThumbnail(handle, detectedRegion);
        }*/

        private void CommonClickHandler() {
            _windowsMenu.Close();
            foreach (ContextMenuStrip menu in _parentMenus)
                menu.Close();
        }

        private void RaiseWindowSelected(WindowHandle handle, ThumbnailRegion region) {
            var evt = WindowSelected;
            if (evt != null)
                evt(this, new WindowSelection(handle, region));
        }

        /// <summary>
        /// Gets an array of stored regions.
        /// </summary>
        private StoredRegion[] GetStoredRegions() {
            if (Settings.Default.SavedRegions == null || Settings.Default.SavedRegions.Count == 0)
                return null;

            StoredRegion[] ret = new StoredRegion[Settings.Default.SavedRegions.Count];
            Settings.Default.SavedRegions.CopyTo(ret);

            Array.Sort<StoredRegion>(ret, (a, b) => {
                return a.Name.CompareTo(b.Name);
            });

            return ret;
        }

        /// <summary>
        /// Gets or sets the window seeker instance used to list windows.
        /// </summary>
        public BaseWindowSeeker WindowSeeker { get; set; }

        public event EventHandler<WindowSelection> WindowSelected;

        ContextMenuStrip[] _parentMenus = new ContextMenuStrip[0];

        /// <summary>
        /// Gets the parent menus which are bound to the context menu handled by this manager.
        /// </summary>
        public ContextMenuStrip[] ParentMenus {
            get {
                return (ContextMenuStrip[])_parentMenus.Clone();
            }
            set {
                if(value == null)
                    _parentMenus = new ContextMenuStrip[0];
                else
                    _parentMenus = (ContextMenuStrip[])value.Clone();
            }
        }

    }
}
