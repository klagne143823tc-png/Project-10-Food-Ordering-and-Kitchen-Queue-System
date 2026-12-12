using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    /// <summary>A reusable menu tile styled for the New Order form.</summary>
    public sealed class MenuItemCard : UserControl
    {
        private readonly Label nameLabel;
        private readonly Label categoryLabel;
        private readonly Label priceLabel;
        private readonly PictureBox imageBox;
        private readonly FoodMenuItem item;
        private bool isSelected;
        private bool isHovered;

        public event EventHandler ItemSelected;
        public string ItemName { get { return item.Name; } }

        public void SetSelected(bool selected)
        {
            if (isSelected == selected) return;
            isSelected = selected;
            Invalidate();
        }

        public MenuItemCard(FoodMenuItem menuItem)
        {
            if (menuItem == null) throw new ArgumentNullException("menuItem");
            item = menuItem;
            item.Changed += ItemChanged;
            BackColor = Color.Transparent;
            BorderStyle = BorderStyle.None;
            Cursor = menuItem.IsAvailable ? Cursors.Hand : Cursors.Default;
            Size = new Size(205, 125);
            Margin = Padding.Empty;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);

            nameLabel = MakeLabel(menuItem.Name, new Point(16, 17), new Font("Segoe UI Semibold", 13F), Color.FromArgb(26, 31, 29));
            nameLabel.AutoSize = false;
            nameLabel.Size = new Size(190, 58);
            nameLabel.AutoEllipsis = true;
            categoryLabel = MakeLabel(menuItem.IsAvailable ? menuItem.Category : "Unavailable today", new Point(16, 174), new Font("Segoe UI", 10F), Color.FromArgb(96, 106, 102));
            categoryLabel.AutoSize = false;
            categoryLabel.Size = new Size(130, 30);
            categoryLabel.AutoEllipsis = true;
            priceLabel = MakeLabel(menuItem.Price.ToString("₱#,##0.00"), new Point(16, 199), new Font("Segoe UI Semibold", 13F), Color.FromArgb(26, 31, 29));
            Image sourceImage = LoadDishImage(menuItem);
            imageBox = new PictureBox { Location = new Point(66, 76), Size = new Size(100, 100), Image = CreateCircularThumbnail(sourceImage, 100), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent, Cursor = Cursor };
            sourceImage.Dispose();
            Controls.Add(nameLabel);
            Controls.Add(categoryLabel);
            Controls.Add(priceLabel);
            Controls.Add(imageBox);
            Click += SelectItem;
            nameLabel.Click += SelectItem;
            categoryLabel.Click += SelectItem;
            priceLabel.Click += SelectItem;
            imageBox.Click += SelectItem;
            MouseEnter += CardMouseEnter;
            MouseLeave += CardMouseLeave;
            nameLabel.MouseEnter += CardMouseEnter;
            categoryLabel.MouseEnter += CardMouseEnter;
            priceLabel.MouseEnter += CardMouseEnter;
            imageBox.MouseEnter += CardMouseEnter;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle card = new Rectangle(2, 2, Width - 8, Height - 10);
            using (var shadow = new SolidBrush(Color.FromArgb(isHovered ? 25 : 14, 50, 42, 32)))
            using (var path = RoundedRectangle(new Rectangle(card.X + 2, card.Y + 4, card.Width, card.Height), 12))
                graphics.FillPath(shadow, path);
            Color face = !item.IsAvailable ? Color.FromArgb(244, 242, 237) : (isSelected ? Color.FromArgb(245, 249, 224) : Color.White);
            using (var path = RoundedRectangle(card, 12))
            using (var fill = new SolidBrush(face))
            using (var edge = new Pen(isSelected ? Color.FromArgb(145, 166, 48) : Color.FromArgb(231, 226, 218), isSelected ? 2F : 1F))
            {
                graphics.FillPath(fill, path);
                graphics.DrawPath(edge, path);
            }
            Rectangle plate = new Rectangle(63, 73, 106, 106);
            using (var plateFill = new SolidBrush(Color.White))
            using (var plateEdge = new Pen(Color.FromArgb(230, 225, 217), 1F))
            {
                graphics.FillEllipse(plateFill, plate);
                graphics.DrawEllipse(plateEdge, plate);
            }
        }

        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void CardMouseEnter(object sender, EventArgs e)
        {
            if (!item.IsAvailable) return;
            isHovered = true;
            Invalidate();
        }

        private void CardMouseLeave(object sender, EventArgs e)
        {
            isHovered = false;
            Invalidate();
        }

        private static Label MakeLabel(string text, Point location, Font font, Color color)
        {
            return new Label { AutoSize = true, Text = text, Location = location, Font = font, ForeColor = color, BackColor = Color.Transparent };
        }

        private void SelectItem(object sender, EventArgs e)
        {
            if (!item.IsAvailable) return;
            ItemSelected?.Invoke(this, EventArgs.Empty);
        }

        private void ItemChanged(object sender, EventArgs e)
        {
            Cursor = item.IsAvailable ? Cursors.Hand : Cursors.Default;
            imageBox.Cursor = Cursor;
            categoryLabel.Text = item.IsAvailable ? item.Category : "Unavailable today";
            priceLabel.Text = item.Price.ToString("₱#,##0.00");
            Color textColor = item.IsAvailable ? Color.FromArgb(26, 31, 29) : Color.FromArgb(109, 113, 110);
            nameLabel.ForeColor = textColor;
            priceLabel.ForeColor = textColor;
            Invalidate();
        }

        private static Image CreateDishImage(FoodMenuItem item)
        {
            var bitmap = new Bitmap(80, 80);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
            Color foodColor = FoodColor(item.Name);
            using (var shadow = new SolidBrush(Color.FromArgb(35, 56, 48, 36)))
            using (var outer = new LinearGradientBrush(new Rectangle(4, 5, 72, 68), Color.White, Color.FromArgb(202, 204, 194), 115F))
            using (var plateRim = new Pen(Color.FromArgb(221, 220, 212), 1.5F))
            using (var inner = new LinearGradientBrush(new Rectangle(13, 13, 54, 51), Color.FromArgb(255, 255, 250), Color.FromArgb(231, 224, 199), 110F))
            using (var food = new LinearGradientBrush(new Rectangle(20, 21, 40, 34), Lighten(foodColor, 35), Darken(foodColor, 30), 115F))
            using (var foodEdge = new Pen(Darken(foodColor, 38), 1F))
            using (var innerEdge = new Pen(Color.FromArgb(245, 241, 224), 1F))
            using (var garnish = new SolidBrush(Color.FromArgb(70, 132, 83)))
            using (var topping = new SolidBrush(Color.FromArgb(244, 199, 88)))
            using (var shine = new SolidBrush(Color.FromArgb(140, 255, 255, 255)))
            using (var foodShine = new SolidBrush(Lighten(foodColor, 48)))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.Transparent);
                graphics.FillEllipse(shadow, 9, 16, 64, 58);
                graphics.FillEllipse(outer, 4, 5, 72, 66);
                graphics.DrawEllipse(plateRim, 5, 6, 70, 64);
                graphics.FillEllipse(inner, 12, 13, 56, 51);
                graphics.DrawEllipse(innerEdge, 15, 15, 50, 45);
                graphics.FillEllipse(food, 20, 21, 40, 34);
                graphics.DrawEllipse(foodEdge, 20, 21, 40, 34);
                graphics.FillEllipse(foodShine, 23, 24, 27, 9);
                graphics.FillEllipse(garnish, 25, 21, 9, 6);
                graphics.FillEllipse(garnish, 45, 37, 9, 6);
                graphics.FillEllipse(topping, 34, 47, 8, 6);
                graphics.FillEllipse(shine, 12, 9, 23, 8);
            }
            }
            return bitmap;
        }

        private static Image LoadDishImage(FoodMenuItem menuItem)
        {
            if (!String.IsNullOrEmpty(menuItem.ThumbnailFile))
            {
                string imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", menuItem.ThumbnailFile);
                if (System.IO.File.Exists(imagePath))
                {
                    try
                    {
                        // Decode while the file stream is open, then detach the bitmap
                        // from the stream so the image remains usable after disposal.
                        using (var stream = new System.IO.FileStream(imagePath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite))
                        using (var source = Image.FromStream(stream, false, true))
                            return new Bitmap(source);
                    }
                    catch (ArgumentException) { }
                    catch (System.Runtime.InteropServices.ExternalException) { }
                    catch (System.IO.IOException) { }
                }
            }
            return CreateDishImage(menuItem);
        }

        private static Image CreateCircularThumbnail(Image source, int diameter)
        {
            var bitmap = new Bitmap(diameter, diameter);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (var clip = new GraphicsPath())
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.Transparent);
                clip.AddEllipse(0, 0, diameter - 1, diameter - 1);
                graphics.SetClip(clip);
                graphics.DrawImage(source, new Rectangle(0, 0, diameter, diameter));
            }
            return bitmap;
        }

        private static Color Lighten(Color color, int amount)
        {
            return Color.FromArgb(Math.Min(255, color.R + amount), Math.Min(255, color.G + amount), Math.Min(255, color.B + amount));
        }

        private static Color Darken(Color color, int amount)
        {
            return Color.FromArgb(Math.Max(0, color.R - amount), Math.Max(0, color.G - amount), Math.Max(0, color.B - amount));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                item.Changed -= ItemChanged;
                if (imageBox != null && imageBox.Image != null) imageBox.Image.Dispose();
            }
            base.Dispose(disposing);
        }

        private static Color FoodColor(string name)
        {
            if (name.IndexOf("Sisig", StringComparison.OrdinalIgnoreCase) >= 0) return Color.FromArgb(166, 91, 49);
            if (name.IndexOf("Adobo", StringComparison.OrdinalIgnoreCase) >= 0) return Color.FromArgb(133, 83, 45);
            if (name.IndexOf("Tapa", StringComparison.OrdinalIgnoreCase) >= 0) return Color.FromArgb(185, 100, 51);
            if (name.IndexOf("Sinigang", StringComparison.OrdinalIgnoreCase) >= 0) return Color.FromArgb(228, 150, 55);
            if (name.IndexOf("Lumpia", StringComparison.OrdinalIgnoreCase) >= 0) return Color.FromArgb(194, 132, 46);
            if (name.IndexOf("Rice", StringComparison.OrdinalIgnoreCase) >= 0) return Color.FromArgb(233, 188, 91);
            if (name.IndexOf("Tea", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Juice", StringComparison.OrdinalIgnoreCase) >= 0) return Color.FromArgb(106, 174, 145);
            if (name.IndexOf("Halo", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Flan", StringComparison.OrdinalIgnoreCase) >= 0) return Color.FromArgb(214, 157, 103);
            return Color.FromArgb(178, 117, 64);
        }
    }
}
