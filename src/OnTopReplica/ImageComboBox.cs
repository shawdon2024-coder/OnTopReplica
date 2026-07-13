using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace OnTopReplica {
    class ImageComboBox : ComboBox {

        public ImageComboBox() {
            DrawMode = DrawMode.OwnerDrawFixed;
            FlatStyle = FlatStyle.Flat;
            BackColor = Color.FromArgb(18, 30, 34);
            ForeColor = EveUiPalette.TextBright;
        }

        protected override void OnDrawItem(DrawItemEventArgs ea) {
            if (ea.Index == -1)
                return;

            Rectangle bounds = ea.Bounds;
            bool selected = (ea.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var surface = new SolidBrush(selected ? EveUiPalette.ButtonHover : EveUiPalette.Panel))
            using (var foreBrush = new SolidBrush(EveUiPalette.TextBright)) {
                ea.Graphics.FillRectangle(surface, bounds);
                int textLeftBound = bounds.Left + 5;

                var drawObject = Items[ea.Index];
                if (drawObject is ImageComboBoxItem) {
                    var drawItem = (ImageComboBoxItem)drawObject;

                    if (drawItem.ImageListIndex != -1 && IconList != null) {
                        int iconTop = bounds.Top + Math.Max(0, (bounds.Height - IconList.ImageSize.Height) / 2);
                        ea.Graphics.DrawImage(IconList.Images[drawItem.ImageListIndex], bounds.Left + 4, iconTop);
                        textLeftBound += IconList.ImageSize.Width + 4;
                    }

                    TextRenderer.DrawText(ea.Graphics, drawItem.Text, ea.Font,
                        new Rectangle(textLeftBound, bounds.Top, bounds.Right - textLeftBound, bounds.Height),
                        EveUiPalette.TextBright, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
                else {
                    TextRenderer.DrawText(ea.Graphics, drawObject.ToString(), ea.Font,
                        new Rectangle(textLeftBound, bounds.Top, bounds.Right - textLeftBound, bounds.Height),
                        EveUiPalette.TextBright, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
        }

        public ImageList IconList { get; set; }

    }

    class ImageComboBoxItem {

        public ImageComboBoxItem() {
            Text = "";
            ImageListIndex = -1;
        }

        public ImageComboBoxItem(string text) {
            if (text == null)
                throw new ArgumentNullException();

            Text = text;
            ImageListIndex = -1;
        }

        public ImageComboBoxItem(string text, int imageListIndex) {
            if (text == null)
                throw new ArgumentNullException();

            Text = text;
            ImageListIndex = imageListIndex;
        }

        public string Text { get; private set; }

        public int ImageListIndex { get; private set; }

        public object Tag { get; set; }

    }
}
