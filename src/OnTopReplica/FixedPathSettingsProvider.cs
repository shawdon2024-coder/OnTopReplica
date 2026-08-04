using System;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Xml;

namespace OnTopReplica {

    public sealed class FixedPathSettingsProvider : SettingsProvider, IApplicationSettingsProvider {

        const string DefaultGroupName = "OnTopReplica.Properties.Settings";
        static readonly object FileSync = new object();
        static bool _legacySettingsChecked;

        string _applicationName = "OnTopReplica";

        public override string ApplicationName {
            get { return _applicationName; }
            set { _applicationName = string.IsNullOrEmpty(value) ? "OnTopReplica" : value; }
        }

        public override void Initialize(string name, NameValueCollection config) {
            base.Initialize(string.IsNullOrEmpty(name) ? GetType().Name : name, config);
            AppPaths.SetupPaths();
            EnsureLegacySettingsMigrated();
        }

        public override SettingsPropertyValueCollection GetPropertyValues(
            SettingsContext context,
            SettingsPropertyCollection properties) {
            lock (FileSync) {
                EnsureLegacySettingsMigrated();

                XmlDocument document = LoadSettingsDocument();
                XmlElement group = FindSettingsGroup(document, GetGroupName(context));
                var values = new SettingsPropertyValueCollection();

                foreach (SettingsProperty property in properties) {
                    var value = new SettingsPropertyValue(property);
                    XmlElement setting = FindSetting(group, property.Name);
                    XmlElement valueElement = setting == null ? null : setting["value"];

                    value.SerializedValue = valueElement == null
                        ? property.DefaultValue
                        : ReadSerializedValue(valueElement, property.SerializeAs);
                    value.IsDirty = false;
                    values.Add(value);
                }

                return values;
            }
        }

        public override void SetPropertyValues(
            SettingsContext context,
            SettingsPropertyValueCollection values) {
            lock (FileSync) {
                EnsureLegacySettingsMigrated();

                XmlDocument document = LoadSettingsDocument();
                XmlElement group = GetOrCreateSettingsGroup(document, GetGroupName(context));

                foreach (SettingsPropertyValue value in values) {
                    if (value.Property.Attributes[typeof(ApplicationScopedSettingAttribute)] != null)
                        continue;

                    XmlElement setting = FindSetting(group, value.Name);
                    if (setting == null) {
                        setting = document.CreateElement("setting");
                        setting.SetAttribute("name", value.Name);
                        group.AppendChild(setting);
                    }

                    setting.SetAttribute("serializeAs", value.Property.SerializeAs.ToString());
                    XmlElement valueElement = setting["value"];
                    if (valueElement == null) {
                        valueElement = document.CreateElement("value");
                        setting.AppendChild(valueElement);
                    }

                    WriteSerializedValue(valueElement, value.SerializedValue, value.Property.SerializeAs);
                    value.IsDirty = false;
                }

                SaveSettingsDocument(document);
            }
        }

        public SettingsPropertyValue GetPreviousVersion(
            SettingsContext context,
            SettingsProperty property) {
            return new SettingsPropertyValue(property) {
                SerializedValue = property.DefaultValue,
                IsDirty = false
            };
        }

        public void Reset(SettingsContext context) {
            lock (FileSync) {
                if (File.Exists(AppPaths.UserSettingsFilePath))
                    File.Delete(AppPaths.UserSettingsFilePath);
            }
        }

        public void Upgrade(SettingsContext context, SettingsPropertyCollection properties) {
            // The fixed file is shared by all versions, so no version-to-version copy is required.
        }

        static string GetGroupName(SettingsContext context) {
            var groupName = context == null ? null : context["GroupName"] as string;
            return string.IsNullOrEmpty(groupName) ? DefaultGroupName : groupName;
        }

        static void EnsureLegacySettingsMigrated() {
            if (_legacySettingsChecked)
                return;

            lock (FileSync) {
                if (_legacySettingsChecked)
                    return;

                string fixedPath = AppPaths.UserSettingsFilePath;
                var legacyConfiguration = ConfigurationManager.OpenExeConfiguration(
                    ConfigurationUserLevel.PerUserRoamingAndLocal);
                string legacyPath = FindLegacySettingsPath(legacyConfiguration.FilePath);
                MigrateLegacySettings(legacyPath, fixedPath);

                _legacySettingsChecked = true;
            }
        }

        static void MigrateLegacySettings(string legacyPath, string fixedPath) {
            if (File.Exists(fixedPath) ||
                string.IsNullOrEmpty(legacyPath) ||
                string.Equals(legacyPath, fixedPath, StringComparison.OrdinalIgnoreCase) ||
                !File.Exists(legacyPath)) {
                return;
            }

            File.Copy(legacyPath, fixedPath, false);
        }

        static string FindLegacySettingsPath(string currentVersionPath) {
            if (!string.IsNullOrEmpty(currentVersionPath) && File.Exists(currentVersionPath))
                return currentVersionPath;

            if (string.IsNullOrEmpty(currentVersionPath))
                return null;

            DirectoryInfo versionDirectory = Directory.GetParent(currentVersionPath);
            DirectoryInfo applicationDirectory = versionDirectory == null ? null : versionDirectory.Parent;
            DirectoryInfo publisherDirectory = applicationDirectory == null ? null : applicationDirectory.Parent;
            return FindMostRecentOnTopReplicaUserConfig(publisherDirectory);
        }

        static string FindMostRecentOnTopReplicaUserConfig(DirectoryInfo publisherDirectory) {
            if (publisherDirectory == null || !publisherDirectory.Exists)
                return null;

            return publisherDirectory.GetDirectories("OnTopReplica.exe_*", SearchOption.TopDirectoryOnly)
                .SelectMany(directory => directory.GetFiles("user.config", SearchOption.AllDirectories))
                .OrderByDescending(file => file.LastWriteTimeUtc)
                .Select(file => file.FullName)
                .FirstOrDefault();
        }

        static XmlDocument LoadSettingsDocument() {
            var document = new XmlDocument { PreserveWhitespace = true };
            if (File.Exists(AppPaths.UserSettingsFilePath)) {
                document.Load(AppPaths.UserSettingsFilePath);
                return document;
            }

            document.AppendChild(document.CreateXmlDeclaration("1.0", "utf-8", null));
            document.AppendChild(document.CreateElement("configuration"));
            return document;
        }

        static XmlElement FindSettingsGroup(XmlDocument document, string groupName) {
            XmlElement userSettings = document.DocumentElement == null
                ? null
                : document.DocumentElement["userSettings"];
            return userSettings == null ? null : userSettings[groupName];
        }

        static XmlElement GetOrCreateSettingsGroup(XmlDocument document, string groupName) {
            XmlElement configuration = document.DocumentElement;
            if (configuration == null) {
                configuration = document.CreateElement("configuration");
                document.AppendChild(configuration);
            }

            XmlElement userSettings = configuration["userSettings"];
            if (userSettings == null) {
                userSettings = document.CreateElement("userSettings");
                configuration.AppendChild(userSettings);
            }

            XmlElement group = userSettings[groupName];
            if (group == null) {
                group = document.CreateElement(groupName);
                userSettings.AppendChild(group);
            }

            return group;
        }

        static XmlElement FindSetting(XmlElement group, string settingName) {
            if (group == null)
                return null;

            foreach (XmlNode node in group.ChildNodes) {
                var setting = node as XmlElement;
                if (setting != null &&
                    setting.Name == "setting" &&
                    string.Equals(setting.GetAttribute("name"), settingName, StringComparison.Ordinal)) {
                    return setting;
                }
            }

            return null;
        }

        static object ReadSerializedValue(XmlElement valueElement, SettingsSerializeAs serializeAs) {
            return serializeAs == SettingsSerializeAs.Xml
                ? (object)valueElement.InnerXml
                : valueElement.InnerText;
        }

        static void WriteSerializedValue(
            XmlElement valueElement,
            object serializedValue,
            SettingsSerializeAs serializeAs) {
            string text = serializedValue == null ? string.Empty : serializedValue.ToString();
            if (serializeAs == SettingsSerializeAs.Xml)
                valueElement.InnerXml = NormalizeXmlSerializedValue(text);
            else
                valueElement.InnerText = text;
        }

        static string NormalizeXmlSerializedValue(string serializedValue) {
            if (string.IsNullOrEmpty(serializedValue))
                return string.Empty;

            var document = new XmlDocument();
            document.LoadXml(serializedValue);
            return document.DocumentElement == null
                ? string.Empty
                : document.DocumentElement.OuterXml;
        }

        static void SaveSettingsDocument(XmlDocument document) {
            string settingsPath = AppPaths.UserSettingsFilePath;
            string temporaryPath = settingsPath + ".tmp";
            string backupPath = settingsPath + ".bak";

            var writerSettings = new XmlWriterSettings {
                Encoding = new System.Text.UTF8Encoding(false),
                Indent = true
            };
            using (XmlWriter writer = XmlWriter.Create(temporaryPath, writerSettings)) {
                document.Save(writer);
            }

            if (File.Exists(settingsPath)) {
                File.Replace(temporaryPath, settingsPath, backupPath, true);
                if (File.Exists(backupPath))
                    File.Delete(backupPath);
            }
            else {
                File.Move(temporaryPath, settingsPath);
            }
        }
    }
}
