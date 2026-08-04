$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$testsRoot = [IO.Path]::GetFullPath($PSScriptRoot) + [IO.Path]::DirectorySeparatorChar
$testRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot ('.tmp-fixed-settings-' + [Guid]::NewGuid().ToString('N'))))

if (-not $testRoot.StartsWith($testsRoot, [StringComparison]::OrdinalIgnoreCase)) {
    throw "Refusing to use a test directory outside the repository tests folder: $testRoot"
}

$providerSource = Get-Content -Raw (Join-Path $repoRoot 'src\OnTopReplica\FixedPathSettingsProvider.cs')
$appPathsStub = @'
namespace OnTopReplica {
    public static class AppPaths {
        public static string TestRoot { get; set; }
        public static string UserSettingsFilePath { get; private set; }

        public static void SetupPaths() {
            System.IO.Directory.CreateDirectory(TestRoot);
            UserSettingsFilePath = System.IO.Path.Combine(TestRoot, "user.config");
        }
    }

    public sealed class XmlSettingsValue : System.Xml.Serialization.IXmlSerializable {
        public string Text { get; set; }

        public System.Xml.Schema.XmlSchema GetSchema() { return null; }

        public void ReadXml(System.Xml.XmlReader reader) {
            Text = reader.ReadElementContentAsString();
        }

        public void WriteXml(System.Xml.XmlWriter writer) {
            writer.WriteString(Text ?? string.Empty);
        }
    }

    [System.Configuration.SettingsProvider(typeof(FixedPathSettingsProvider))]
    [System.Configuration.SettingsGroupName("OnTopReplica.Properties.Settings")]
    public sealed class XmlTestSettings : System.Configuration.ApplicationSettingsBase {
        [System.Configuration.UserScopedSetting]
        public XmlSettingsValue XmlValue {
            get { return (XmlSettingsValue)this["XmlValue"]; }
            set { this["XmlValue"] = value; }
        }

        [System.Configuration.UserScopedSetting]
        [System.Configuration.DefaultSettingValue("0, 0")]
        public System.Drawing.Point WindowLocation {
            get { return (System.Drawing.Point)this["WindowLocation"]; }
            set { this["WindowLocation"] = value; }
        }
    }
}
'@

function New-TestProperty {
    param(
        [string]$Name,
        [System.Configuration.SettingsSerializeAs]$SerializeAs,
        [object]$DefaultValue
    )

    $property = New-Object System.Configuration.SettingsProperty $Name
    $property.PropertyType = [string]
    $property.SerializeAs = $SerializeAs
    $property.DefaultValue = $DefaultValue
    $property.Attributes.Add(
        [System.Configuration.UserScopedSettingAttribute],
        (New-Object System.Configuration.UserScopedSettingAttribute))
    return $property
}

function New-TestValue {
    param(
        [System.Configuration.SettingsProperty]$Property,
        [object]$SerializedValue
    )

    $value = New-Object System.Configuration.SettingsPropertyValue $Property
    $value.SerializedValue = $SerializedValue
    return $value
}

function ConvertTo-NormalizedXmlFragment {
    param([string]$Fragment)

    $document = New-Object System.Xml.XmlDocument
    $document.PreserveWhitespace = $false
    $document.LoadXml("<root>$Fragment</root>")
    return $document.DocumentElement.InnerXml
}

try {
    Add-Type -AssemblyName System.Drawing
    Add-Type -TypeDefinition ($providerSource + $appPathsStub) -ReferencedAssemblies @(
        [System.Uri].Assembly.Location,
        [System.Configuration.ConfigurationManager].Assembly.Location,
        [System.Drawing.Point].Assembly.Location,
        [System.Xml.XmlDocument].Assembly.Location)

    [OnTopReplica.AppPaths]::TestRoot = $testRoot
    [IO.Directory]::CreateDirectory($testRoot) | Out-Null

    $legacyPath = Join-Path $testRoot 'legacy.config'
    $migrationTarget = Join-Path $testRoot 'migrated.config'
    $legacyContent = '<configuration><userSettings><OnTopReplica.Properties.Settings /></userSettings></configuration>'
    [IO.File]::WriteAllText($legacyPath, $legacyContent)

    $migrationMethod = [OnTopReplica.FixedPathSettingsProvider].GetMethod(
        'MigrateLegacySettings',
        [Reflection.BindingFlags]::Static -bor [Reflection.BindingFlags]::NonPublic)
    if ($null -eq $migrationMethod) {
        throw 'The provider does not expose its legacy migration helper for verification.'
    }
    $migrationMethod.Invoke($null, [object[]]@([string]$legacyPath, [string]$migrationTarget)) | Out-Null
    if ([IO.File]::ReadAllText($migrationTarget) -ne $legacyContent) {
        throw 'The provider did not migrate the legacy user.config content.'
    }

    $existingContent = '<configuration><existing /></configuration>'
    [IO.File]::WriteAllText($migrationTarget, $existingContent)
    [IO.File]::WriteAllText($legacyPath, '<configuration><replacement /></configuration>')
    $migrationMethod.Invoke($null, [object[]]@([string]$legacyPath, [string]$migrationTarget)) | Out-Null
    if ([IO.File]::ReadAllText($migrationTarget) -ne $existingContent) {
        throw 'The provider overwrote an existing fixed user.config during migration.'
    }

    $legacyPublisherRoot = Join-Path $testRoot 'LegacyPublisher'
    $olderLegacyPath = Join-Path $legacyPublisherRoot 'OnTopReplica.exe_Url_old\3.5.4.0\user.config'
    $newerLegacyPath = Join-Path $legacyPublisherRoot 'OnTopReplica.exe_Url_new\3.5.4.1\user.config'
    $futureVersionPath = Join-Path $legacyPublisherRoot 'OnTopReplica.exe_Url_future\3.5.5.0\user.config'
    $sameFolderOlderPath = Join-Path $legacyPublisherRoot 'OnTopReplica.exe_Url_future\3.5.4.0\user.config'
    [IO.Directory]::CreateDirectory((Split-Path -Parent $olderLegacyPath)) | Out-Null
    [IO.Directory]::CreateDirectory((Split-Path -Parent $newerLegacyPath)) | Out-Null
    [IO.Directory]::CreateDirectory((Split-Path -Parent $futureVersionPath)) | Out-Null
    [IO.Directory]::CreateDirectory((Split-Path -Parent $sameFolderOlderPath)) | Out-Null
    [IO.File]::WriteAllText($olderLegacyPath, '<configuration><older /></configuration>')
    [IO.File]::WriteAllText($newerLegacyPath, '<configuration><newer /></configuration>')
    [IO.File]::WriteAllText($sameFolderOlderPath, '<configuration><same-folder-older /></configuration>')
    [IO.File]::SetLastWriteTimeUtc($olderLegacyPath, [DateTime]::UtcNow.AddMinutes(-5))
    [IO.File]::SetLastWriteTimeUtc($newerLegacyPath, [DateTime]::UtcNow)
    [IO.File]::SetLastWriteTimeUtc($sameFolderOlderPath, [DateTime]::UtcNow.AddMinutes(-2))

    $findLegacyMethod = [OnTopReplica.FixedPathSettingsProvider].GetMethod(
        'FindLegacySettingsPath',
        [Reflection.BindingFlags]::Static -bor [Reflection.BindingFlags]::NonPublic)
    if ($null -eq $findLegacyMethod) {
        throw 'The provider does not expose its legacy-path selection helper for verification.'
    }
    $selectedLegacyPath = $findLegacyMethod.Invoke($null, [object[]]@([string]$futureVersionPath))
    if (-not [string]::Equals($selectedLegacyPath, $newerLegacyPath, [StringComparison]::OrdinalIgnoreCase)) {
        throw "The provider did not select the most recently used legacy config. Actual: $selectedLegacyPath"
    }

    $legacyUserConfig = @'
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <userSettings>
    <OnTopReplica.Properties.Settings>
      <setting name="XmlValue" serializeAs="Xml">
        <value><XmlSettingsValue>legacy-layout</XmlSettingsValue></value>
      </setting>
      <setting name="WindowLocation" serializeAs="String">
        <value>7, 8</value>
      </setting>
    </OnTopReplica.Properties.Settings>
  </userSettings>
</configuration>
'@
    [IO.File]::WriteAllText((Join-Path $testRoot 'user.config'), $legacyUserConfig)

    $provider = New-Object OnTopReplica.FixedPathSettingsProvider
    $provider.Initialize('FixedPathSettingsProviderRoundTrip', (New-Object Collections.Specialized.NameValueCollection))

    $xmlTestSettings = New-Object OnTopReplica.XmlTestSettings
    if ($xmlTestSettings.Properties['XmlValue'].SerializeAs -ne [System.Configuration.SettingsSerializeAs]::Xml) {
        throw "IXmlSerializable settings must use XML serialization, but runtime selected $($xmlTestSettings.Properties['XmlValue'].SerializeAs)."
    }
    if ($xmlTestSettings.XmlValue.Text -ne 'legacy-layout') {
        throw 'ApplicationSettingsBase did not read an XML value from the migrated user.config format.'
    }
    if ($xmlTestSettings.WindowLocation.X -ne 7 -or $xmlTestSettings.WindowLocation.Y -ne 8) {
        throw 'ApplicationSettingsBase did not read a window location from the migrated user.config format.'
    }
    $xmlValue = New-Object OnTopReplica.XmlSettingsValue
    $xmlValue.Text = 'layout-round-trip'
    $xmlTestSettings.XmlValue = $xmlValue
    $xmlTestSettings.WindowLocation = New-Object Drawing.Point 123,456
    $xmlTestSettings.Save()

    $reloadedSettings = New-Object OnTopReplica.XmlTestSettings
    if ($reloadedSettings.XmlValue.Text -ne 'layout-round-trip') {
        throw 'ApplicationSettingsBase did not reload an XML setting through the fixed provider.'
    }
    if ($reloadedSettings.WindowLocation.X -ne 123 -or $reloadedSettings.WindowLocation.Y -ne 456) {
        throw 'ApplicationSettingsBase did not reload a window-location setting through the fixed provider.'
    }

    $context = New-Object System.Configuration.SettingsContext
    $context['GroupName'] = 'OnTopReplica.Properties.Settings'

    $language = New-TestProperty 'Language' ([System.Configuration.SettingsSerializeAs]::String) '(Default)'
    $layouts = New-TestProperty 'SavedMonitorLayouts' ([System.Configuration.SettingsSerializeAs]::Xml) $null
    $properties = New-Object System.Configuration.SettingsPropertyCollection
    $properties.Add($language)
    $properties.Add($layouts)

    $layoutXml = '<StoredMonitorLayoutArray><StoredMonitorLayout name="RoundTrip"><PositionLocked>True</PositionLocked></StoredMonitorLayout></StoredMonitorLayoutArray>'
    $values = New-Object System.Configuration.SettingsPropertyValueCollection
    $values.Add((New-TestValue $language 'zh-CN'))
    $values.Add((New-TestValue $layouts $layoutXml))
    $provider.SetPropertyValues($context, $values)

    $settingsPath = Join-Path $testRoot 'user.config'
    if (-not (Test-Path -LiteralPath $settingsPath -PathType Leaf)) {
        throw 'The provider did not create the fixed user.config file.'
    }

    $loaded = $provider.GetPropertyValues($context, $properties)
    if ($loaded['Language'].SerializedValue -ne 'zh-CN') {
        throw 'The provider did not round-trip a string setting.'
    }
    if ((ConvertTo-NormalizedXmlFragment $loaded['SavedMonitorLayouts'].SerializedValue) -ne
        (ConvertTo-NormalizedXmlFragment $layoutXml)) {
        throw "The provider did not round-trip an XML setting. Actual: $($loaded['SavedMonitorLayouts'].SerializedValue)"
    }

    $languageOnly = New-Object System.Configuration.SettingsPropertyValueCollection
    $languageOnly.Add((New-TestValue $language 'en-US'))
    $provider.SetPropertyValues($context, $languageOnly)

    $loadedAgain = $provider.GetPropertyValues($context, $properties)
    if ($loadedAgain['Language'].SerializedValue -ne 'en-US') {
        throw 'The provider did not update an existing string setting.'
    }
    if ((ConvertTo-NormalizedXmlFragment $loadedAgain['SavedMonitorLayouts'].SerializedValue) -ne
        (ConvertTo-NormalizedXmlFragment $layoutXml)) {
        throw "Updating one setting removed an existing XML setting. Actual: $($loadedAgain['SavedMonitorLayouts'].SerializedValue)"
    }

    [xml](Get-Content -Raw -LiteralPath $settingsPath) | Out-Null
    Write-Host 'Fixed-path settings provider round-trip passed.'
}
finally {
    if (Test-Path -LiteralPath $testRoot) {
        Remove-Item -LiteralPath $testRoot -Recurse -Force
    }
}
