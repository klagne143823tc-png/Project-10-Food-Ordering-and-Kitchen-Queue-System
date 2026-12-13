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
    public partial class Kitchen_queue : Form
    {
        public Kitchen_queue()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            AppScreenBuilder.Build(this, "Kitchen queue");
        }
    }

    /// <summary>Static design-time preview; runtime tickets are rendered from the saved order queue.</summary>
    public sealed class KitchenQueueDesignerPreview : Control
    {
        private readonly Color canvas = Color.FromArgb(250, 248, 245);
        private readonly Color ink = Color.FromArgb(26, 31, 29);
        private readonly Color muted = Color.FromArgb(96, 106, 102);
        private readonly Color green = Color.FromArgb(242, 76, 19);
        private readonly Color line = Color.FromArgb(224, 221, 212);
        private Graphics previewGraphics;

        public KitchenQueueDesignerPreview()
        {
            BackColor = Color.White;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            previewGraphics = e.Graphics;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            e.Graphics.ScaleTransform(Width / 1440F, Height / 900F);
            e.Graphics.Clear(canvas);
            using (var white = new SolidBrush(Color.White))
            using (var greenBrush = new SolidBrush(green))
            using (var inkBrush = new SolidBrush(ink))
            using (var mutedBrush = new SolidBrush(muted))
            using (var linePen = new Pen(line))
            using (var title = new Font("Segoe UI", 27F, FontStyle.Bold))
            using (var heading = new Font("Segoe UI", 20F, FontStyle.Bold))
            using (var body = new Font("Segoe UI", 11F))
            using (var small = new Font("Segoe UI", 9F))
            using (var bold = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (var whiteBold = new Font("Segoe UI", 10F, FontStyle.Bold))
            {
                e.Graphics.FillRectangle(white, 0, 0, 230, 900);
                e.Graphics.FillRectangle(greenBrush, 22, 25, 52, 52);
                Draw("FQ", bold, white, new RectangleF(22, 25, 52, 52), StringAlignment.Center);
                Draw("Food Ordering", bold, inkBrush, new RectangleF(84, 25, 136, 25));
                Draw("& Kitchen Queue", body, mutedBrush, new RectangleF(84, 51, 136, 25));
                string[] nav = { "Dashboard", "New order", "Kitchen queue", "Ready orders", "Menu", "Reports" };
                for (int i = 0; i < nav.Length; i++)
                {
                    RectangleF bounds = new RectangleF(14, 112 + i * 58, 202, 48);
                    if (i == 2) e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(255, 235, 222)), bounds);
                    Draw(nav[i], i == 2 ? bold : body, i == 2 ? greenBrush : mutedBrush, new RectangleF(bounds.X + 14, bounds.Y, bounds.Width - 20, bounds.Height));
                }
                Draw("Kitchen queue", title, inkBrush, new RectangleF(260, 20, 650, 54));
                Draw("Oldest order first. Tickets turn red when they wait longer than the target.", body, mutedBrush, new RectangleF(262, 74, 760, 26));
                string[] counts = { "New 3", "Accepted 1", "Preparing 1", "Ready 2", "Target 12 min" };
                int[] countX = { 760, 885, 1035, 1175, 1300 };
                for (int i = 0; i < counts.Length; i++)
                {
                    RectangleF pill = new RectangleF(countX[i], 27, i == 4 ? 112 : 118, 38);
                    using (var pillBrush = new SolidBrush(i == 0 ? Color.FromArgb(231, 239, 255) : i == 1 ? Color.FromArgb(239, 232, 255) : i == 2 ? Color.FromArgb(255, 242, 219) : i == 3 ? Color.FromArgb(222, 243, 233) : Color.White))
                    {
                        e.Graphics.FillEllipse(pillBrush, pill);
                        Draw(counts[i], small, i == 4 ? inkBrush : greenBrush, pill, StringAlignment.Center);
                    }
                }

                string[,] tickets = {
                    { "#1048", "15 min", "Dine-in · Table 4", "PREPARING", "2 × Pork Sisig\n   Extra spicy\n1 × Garlic Rice · Large\n1 × Calamansi Juice", "Note: No onions on one sisig", "Mark ready" },
                    { "#1049", "11 min", "Takeout · Mika R.", "ACCEPTED", "1 × Chicken Adobo Rice\n2 × Lumpia Shanghai · 6 pieces each", "", "Start preparing" },
                    { "#1050", "8 min", "Pickup · Mr. Santos", "NEW", "3 × Beef Tapa Silog", "Note: Eggs sunny side up", "Accept order" },
                    { "#1051", "5 min", "Dine-in · Table 7", "NEW", "1 × Sinigang na Baboy\n2 × Steamed Rice\n1 × Iced Tea · Less ice", "", "Accept order" },
                    { "#1052", "2 min", "Dine-in · Table 2", "NEW", "2 × Leche Flan", "", "Accept order" }
                };
                for (int i = 0; i < tickets.GetLength(0); i++)
                {
                    int col = i % 3, row = i / 3;
                    RectangleF card = new RectangleF(260 + col * 378, 120 + row * 315, 356, 292);
                    e.Graphics.FillRectangle(white, card);
                    e.Graphics.DrawRectangle(linePen, card.X, card.Y, card.Width, card.Height);
                    if (i == 0)
                    {
                        using (var alert = new SolidBrush(Color.FromArgb(185, 42, 31))) e.Graphics.FillRectangle(alert, card.X, card.Y, card.Width, 38);
                        Draw("Over target by 3 min", bold, white, new RectangleF(card.X + 16, card.Y, card.Width - 32, 38));
                    }
                    Draw(tickets[i, 0], heading, inkBrush, new RectangleF(card.X + 18, card.Y + (i == 0 ? 48 : 16), 160, 42));
                    Draw(tickets[i, 1], bold, i == 0 ? new SolidBrush(Color.FromArgb(185, 42, 31)) : inkBrush, new RectangleF(card.Right - 110, card.Y + (i == 0 ? 53 : 21), 90, 32), StringAlignment.Far);
                    Draw(tickets[i, 2] + " · " + tickets[i, 3], small, mutedBrush, new RectangleF(card.X + 18, card.Y + 91, card.Width - 36, 25));
                    e.Graphics.DrawLine(linePen, card.X + 18, card.Y + 123, card.Right - 18, card.Y + 123);
                    Draw(tickets[i, 4], body, inkBrush, new RectangleF(card.X + 20, card.Y + 137, card.Width - 40, 95));
                    if (!String.IsNullOrEmpty(tickets[i, 5]))
                    {
                        using (var note = new SolidBrush(Color.FromArgb(255, 242, 219))) e.Graphics.FillRectangle(note, card.X + 18, card.Y + 232, card.Width - 36, 30);
                        Draw(tickets[i, 5], small, new SolidBrush(Color.FromArgb(145, 77, 18)), new RectangleF(card.X + 28, card.Y + 232, card.Width - 56, 30));
                    }
                    using (var button = new SolidBrush(green)) e.Graphics.FillRectangle(button, card.X + 18, card.Bottom - 51, card.Width - 36, 38);
                    Draw(tickets[i, 6], whiteBold, white, new RectangleF(card.X + 18, card.Bottom - 51, card.Width - 36, 38), StringAlignment.Center);
                }
            }
        }

        private void Draw(string text, Font font, Brush brush, RectangleF bounds, StringAlignment alignment = StringAlignment.Near)
        {
            using (var format = new StringFormat { Alignment = alignment, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
                previewGraphics.DrawString(text, font, brush, bounds, format);
        }
    }
}
