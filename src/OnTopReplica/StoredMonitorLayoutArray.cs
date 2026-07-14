using System;
using System.Collections.Generic;
using System.Drawing;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace OnTopReplica {

    public class StoredMonitorLayoutArray : List<StoredMonitorLayout>, IXmlSerializable {

        public System.Xml.Schema.XmlSchema GetSchema() {
            return null;
        }

        public void ReadXml(XmlReader reader) {
            Clear();

            var doc = XDocument.Load(reader);
            foreach (var xmlLayout in doc.Descendants("StoredMonitorLayout")) {
                var layout = ParseLayout(xmlLayout);
                if (layout != null) {
                    Add(layout);
                }
            }
        }

        private StoredMonitorLayout ParseLayout(XElement xmlLayout) {
            var xName = xmlLayout.Attribute("name");
            if (xName == null || string.IsNullOrWhiteSpace(xName.Value))
                return null;

            var xBounds = xmlLayout.Element("Bounds");
            if (xBounds == null)
                return null;

            var bounds = ParseRectangle(xBounds);
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return null;

            string screenDeviceName = string.Empty;
            var xScreen = xmlLayout.Element("ScreenDeviceName");
            if (xScreen != null)
                screenDeviceName = xScreen.Value;

            string monitorTitle = string.Empty;
            var xMonitorTitle = xmlLayout.Element("MonitorTitle");
            if (xMonitorTitle != null)
                monitorTitle = xMonitorTitle.Value;

            bool positionLocked = false;
            var xPositionLocked = xmlLayout.Element("PositionLocked");
            if (xPositionLocked != null)
                Boolean.TryParse(xPositionLocked.Value, out positionLocked);

            return new StoredMonitorLayout(
                bounds, xName.Value, screenDeviceName, monitorTitle, positionLocked);
        }

        private Rectangle ParseRectangle(XElement xRectangle) {
            var r = new Rectangle();
            try {
                r.X = Int32.Parse(xRectangle.Element("X").Value);
                r.Y = Int32.Parse(xRectangle.Element("Y").Value);
                r.Width = Int32.Parse(xRectangle.Element("Width").Value);
                r.Height = Int32.Parse(xRectangle.Element("Height").Value);
            }
            catch (Exception ex) {
                System.Diagnostics.Debug.Fail("Failure while parsing monitor layout bounds.", ex.ToString());
            }
            return r;
        }

        public void WriteXml(XmlWriter writer) {
            foreach (var layout in this) {
                WriteLayout(writer, layout);
            }
        }

        private void WriteLayout(XmlWriter writer, StoredMonitorLayout layout) {
            writer.WriteStartElement("StoredMonitorLayout");
            writer.WriteAttributeString("name", layout.Name);

            writer.WriteStartElement("Bounds");
            writer.WriteElementString("X", layout.Bounds.X.ToString());
            writer.WriteElementString("Y", layout.Bounds.Y.ToString());
            writer.WriteElementString("Width", layout.Bounds.Width.ToString());
            writer.WriteElementString("Height", layout.Bounds.Height.ToString());
            writer.WriteEndElement();

            writer.WriteElementString("ScreenDeviceName", layout.ScreenDeviceName ?? string.Empty);
            writer.WriteElementString("MonitorTitle", layout.MonitorTitle ?? string.Empty);
            writer.WriteElementString("PositionLocked", layout.PositionLocked.ToString());

            writer.WriteEndElement();
        }

    }

}
