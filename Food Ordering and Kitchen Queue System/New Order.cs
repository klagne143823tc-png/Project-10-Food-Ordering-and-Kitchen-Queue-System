using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class New_Order : Form
    {
        public New_Order()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            AppScreenBuilder.Build(this, "New order");
        }
    }

    /// <summary>Static design-time mockup; the interactive screen is built by AppScreenBuilder at runtime.</summary>
    public sealed class NewOrderDesignerPreview : Control
    {
        private readonly Color canvas = Color.FromArgb(250, 248, 245);
        private readonly Color ink = Color.FromArgb(26, 31, 29);
        private readonly Color muted = Color.FromArgb(96, 106, 102);
        private readonly Color green = Color.FromArgb(242, 76, 19);
        private readonly Color line = Color.FromArgb(224, 221, 212);

        public NewOrderDesignerPreview()
        {
            BackColor = Color.White;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            float scaleX = Width / 1440F;
            float scaleY = Height / 900F;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            e.Graphics.ScaleTransform(scaleX, scaleY);
            e.Graphics.Clear(canvas);

            using (var white = new SolidBrush(Color.White))
            using (var inkBrush = new SolidBrush(ink))
            using (var mutedBrush = new SolidBrush(muted))
            using (var greenBrush = new SolidBrush(green))
            using (var greenSoft = new SolidBrush(Color.FromArgb(255, 235, 222)))
            using (var unavailableBrush = new SolidBrush(Color.FromArgb(243, 241, 236)))
            using (var linePen = new Pen(line))
            using (var regular = new Font("Segoe UI", 10F))
            using (var small = new Font("Segoe UI", 9F))
            using (var bold = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (var title = new Font("Segoe UI", 27F, FontStyle.Bold))
            using (var cardTitle = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (var heading = new Font("Segoe UI", 19F, FontStyle.Bold))
            using (var whiteBold = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (var badgeFont = new Font("Segoe UI", 15F, FontStyle.Bold))
            {
                e.Graphics.FillRectangle(white, 0, 0, 230, 900);
                e.Graphics.FillRectangle(greenBrush, 22, 25, 52, 52);
                DrawText(e.Graphics, "FQ", badgeFont, white, new RectangleF(22, 25, 52, 52), StringAlignment.Center, StringAlignment.Center);
                DrawText(e.Graphics, "Food Ordering", bold, inkBrush, new RectangleF(84, 25, 136, 25));
                DrawText(e.Graphics, "& Kitchen Queue", regular, mutedBrush, new RectangleF(84, 51, 136, 25));

                string[] nav = { "Dashboard", "New order", "Kitchen queue", "Ready orders", "Menu", "Reports" };
                for (int i = 0; i < nav.Length; i++)
                {
                    RectangleF bounds = new RectangleF(14, 112 + i * 58, 202, 48);
                    if (i == 1) e.Graphics.FillRectangle(greenSoft, bounds);
                    DrawText(e.Graphics, nav[i], i == 1 ? bold : regular, i == 1 ? greenBrush : mutedBrush, new RectangleF(bounds.X + 14, bounds.Y, bounds.Width - 20, bounds.Height), StringAlignment.Near, StringAlignment.Center);
                }

                DrawText(e.Graphics, "New order", title, inkBrush, new RectangleF(260, 20, 740, 54));
                DrawText(e.Graphics, "Choose items, set the order type, then send it to the kitchen.", regular, mutedBrush, new RectangleF(262, 74, 750, 26));
                DrawBox(e.Graphics, white, linePen, new RectangleF(260, 111, 770, 40));
                DrawText(e.Graphics, "Search items", regular, mutedBrush, new RectangleF(276, 111, 730, 40));

                string[] categories = { "All", "Mains", "Soups", "Sides", "Snacks", "Desserts", "Drinks" };
                for (int i = 0; i < categories.Length; i++)
                {
                    RectangleF bounds = new RectangleF(260 + i * 100, 165, 88, 38);
                    e.Graphics.FillRectangle(i == 0 ? greenBrush : white, bounds);
                    e.Graphics.DrawRectangle(linePen, bounds.X, bounds.Y, bounds.Width, bounds.Height);
                    DrawText(e.Graphics, categories[i], small, i == 0 ? white : inkBrush, bounds, StringAlignment.Center, StringAlignment.Center);
                }

                string[,] items = {
                    { "Pork Sisig", "Mains", "₱220.00" }, { "Chicken Adobo Rice", "Mains", "₱180.00" }, { "Beef Tapa Silog", "Mains", "₱195.00" },
                    { "Sinigang na Baboy", "Soups", "₱260.00" }, { "Lumpia Shanghai", "Snacks", "₱120.00" }, { "Rice", "Sides", "₱20.00" },
                    { "Halo-halo", "Unavailable today", "₱130.00" }, { "Leche Flan", "Desserts", "₱95.00" }, { "Iced Tea", "Drinks", "₱60.00" },
                    { "Calamansi Juice", "Drinks", "₱70.00" }
                };
                for (int i = 0; i < items.GetLength(0); i++)
                {
                    int col = i % 3;
                    int row = i / 3;
                    RectangleF card = new RectangleF(260 + col * 254, 218 + row * 156, 232, 140);
                    e.Graphics.FillRectangle(i == 6 ? unavailableBrush : white, card);
                    e.Graphics.DrawRectangle(linePen, card.X, card.Y, card.Width, card.Height);
                    DrawText(e.Graphics, items[i, 0], cardTitle, inkBrush, new RectangleF(card.X + 16, card.Y + 12, 150, 40));
                    DrawText(e.Graphics, items[i, 1], small, mutedBrush, new RectangleF(card.X + 16, card.Y + 62, 150, 24));
                    DrawText(e.Graphics, items[i, 2], bold, inkBrush, new RectangleF(card.X + 16, card.Y + 101, 150, 25));
                    using (var plate = new SolidBrush(Color.FromArgb(246, 239, 222)))
                    using (var food = new SolidBrush(i % 2 == 0 ? Color.FromArgb(189, 127, 61) : Color.FromArgb(218, 173, 75)))
                    {
                        e.Graphics.FillEllipse(white, card.X + 170, card.Y + 40, 52, 52);
                        e.Graphics.DrawEllipse(linePen, card.X + 170, card.Y + 40, 52, 52);
                        e.Graphics.FillEllipse(plate, card.X + 176, card.Y + 46, 40, 40);
                        e.Graphics.FillEllipse(food, card.X + 184, card.Y + 54, 24, 24);
                    }
                }

                RectangleF cart = new RectangleF(1050, 111, 360, 666);
                DrawBox(e.Graphics, white, linePen, cart);
                DrawText(e.Graphics, "Current order", heading, inkBrush, new RectangleF(1072, 129, 300, 36));
                DrawText(e.Graphics, "Choose a table or customer", small, mutedBrush, new RectangleF(1072, 166, 300, 24));
                string[] orderTypes = { "Dine-in", "Takeout", "Pickup" };
                for (int i = 0; i < orderTypes.Length; i++)
                {
                    RectangleF bounds = new RectangleF(1070 + i * 108, 203, 102, 38);
                    e.Graphics.FillRectangle(i == 0 ? greenBrush : white, bounds);
                    e.Graphics.DrawRectangle(linePen, bounds.X, bounds.Y, bounds.Width, bounds.Height);
                    DrawText(e.Graphics, orderTypes[i], small, i == 0 ? white : inkBrush, bounds, StringAlignment.Center, StringAlignment.Center);
                }
                DrawText(e.Graphics, "Table", bold, inkBrush, new RectangleF(1072, 256, 120, 24));
                DrawBox(e.Graphics, white, linePen, new RectangleF(1072, 284, 316, 38));
                DrawText(e.Graphics, "Table 5 · free", regular, inkBrush, new RectangleF(1084, 284, 290, 38));
                DrawText(e.Graphics, "Add menu items to start this order.", small, mutedBrush, new RectangleF(1072, 354, 316, 48));
                e.Graphics.DrawLine(linePen, 1072, 654, 1388, 654);
                DrawText(e.Graphics, "Subtotal", regular, mutedBrush, new RectangleF(1072, 669, 150, 26));
                DrawText(e.Graphics, "₱0.00", bold, inkBrush, new RectangleF(1230, 669, 158, 26), StringAlignment.Far, StringAlignment.Center);
                DrawText(e.Graphics, "Total", heading, inkBrush, new RectangleF(1072, 704, 150, 35));
                DrawText(e.Graphics, "₱0.00", heading, inkBrush, new RectangleF(1230, 704, 158, 35), StringAlignment.Far, StringAlignment.Center);
                e.Graphics.FillRectangle(greenBrush, 1072, 746, 316, 46);
                DrawText(e.Graphics, "Pay", whiteBold, white, new RectangleF(1072, 746, 316, 46), StringAlignment.Center, StringAlignment.Center);
            }
        }

        private static void DrawText(Graphics graphics, string text, Font font, Brush brush, RectangleF bounds, StringAlignment horizontal = StringAlignment.Near, StringAlignment vertical = StringAlignment.Center)
        {
            using (var format = new StringFormat { Alignment = horizontal, LineAlignment = vertical, Trimming = StringTrimming.EllipsisCharacter })
                graphics.DrawString(text, font, brush, bounds, format);
        }

        private static void DrawBox(Graphics graphics, Brush brush, Pen pen, RectangleF bounds)
        {
            graphics.FillRectangle(brush, bounds);
            graphics.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width, bounds.Height);
        }
    }
}
