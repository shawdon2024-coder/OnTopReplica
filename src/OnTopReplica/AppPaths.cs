using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace OnTopReplica {
    public static class AppPaths {

        const string AppDataFolder = "OnTopReplica";

        public static void SetupPaths() {
            var roamingAppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var roamingAppDataApplicationPath = Path.Combine(roamingAppData, AppDataFolder);
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var localAppDataApplicationPath = Path.Combine(localAppData, AppDataFolder);

            if (!Directory.Exists(roamingAppDataApplicationPath)) {
                Directory.CreateDirectory(roamingAppDataApplicationPath);
            }
            if (!Directory.Exists(localAppDataApplicationPath)) {
                Directory.CreateDirectory(localAppDataApplicationPath);
            }
            PrivateRoamingFolderPath = roamingAppDataApplicationPath;
            UserSettingsFilePath = Path.Combine(localAppData, AppDataFolder, "user.config");
        }

        public static string PrivateRoamingFolderPath { get; private set; }

        public static string UserSettingsFilePath { get; private set; }

        public static string GenerateCrashDumpPath() {
            var now = DateTime.Now;

            string dump = string.Format("OnTopReplica-dump-{0}{1}{2}-{3}{4}.txt",
                now.Year, now.Month, now.Day,
                now.Hour, now.Minute);

            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), dump);
        }
    }
}
