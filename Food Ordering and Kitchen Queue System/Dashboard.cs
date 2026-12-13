using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            AppScreenBuilder.Build(this, "Dashboard");
            return;
#pragma warning disable 0162
            AddMenuItemControls();
            AddPaymentQr();
            FixCartTotalLayout();
            ApplyRoleAccess();
#pragma warning restore 0162
        }

        private void FixCartTotalLayout()
        {
            screenLabel24.AutoSize = false;
            screenLabel24.Text = "Total";
            screenLabel24.Location = new Point(22, 393);
            screenLabel24.Size = new Size(120, 41);
            screenLabel24.TextAlign = ContentAlignment.MiddleLeft;

            var amount = new Label
            {
                AutoSize = false,
                Text = "₱635.04",
                Location = new Point(215, 393),
                Size = new Size(227, 41),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI Semibold", 18F),
                ForeColor = Color.FromArgb(26, 31, 29),
                BackColor = Color.Transparent
            };
            cartPanel.Controls.Add(amount);
            amount.BringToFront();
        }

        private void ApplyRoleAccess()
        {
            UserAccount account = UserSession.Current;
            if (account == null) return; // Keep all pages visible in the Visual Studio designer preview.

            designerLabel4.Text = account.FullName;
            designerLabel5.Text = account.Role == StaffRole.AdminManager ? "Admin / Manager" : account.Role == StaffRole.Cashier ? "Cashier" : "Kitchen staff";

            var allowed = new System.Collections.Generic.HashSet<int>();
            if (account.Role == StaffRole.AdminManager)
                for (int index = 0; index <= 6; index++) allowed.Add(index);
            else if (account.Role == StaffRole.Cashier)
            {
                allowed.Add(1); // New order
                allowed.Add(2); // Payment and receipt
                allowed.Add(4); // Ready orders
            }
            else
            {
                allowed.Add(3); // Kitchen queue
                allowed.Add(4); // Ready orders
            }

            foreach (Control control in sidebarPanel.Controls)
            {
                var button = control as Button;
                if (button != null && button.Tag is int)
                    button.Visible = allowed.Contains((int)button.Tag);
            }

            for (int pageIndex = screenTabs.TabPages.Count - 1; pageIndex >= 0; pageIndex--)
            {
                int id = ScreenId(screenTabs.TabPages[pageIndex].Name);
                if (!allowed.Contains(id)) screenTabs.TabPages.RemoveAt(pageIndex);
            }

            int firstScreen = account.Role == StaffRole.AdminManager ? 0 : account.Role == StaffRole.Cashier ? 1 : 3;
            SelectScreen(firstScreen);
        }

        private static int ScreenId(string pageName)
        {
            if (pageName == "dashboardPage") return 0;
            if (pageName == "newOrderPage") return 1;
            if (pageName == "paymentPage") return 2;
            if (pageName == "kitchenPage") return 3;
            if (pageName == "readyPage") return 4;
            if (pageName == "menuPage") return 5;
            if (pageName == "reportsPage") return 6;
            return -1;
        }

        private void AddMenuItemControls()
        {
            var items = FoodMenuCatalog.GetAll();

            foreach (Control control in new Control[] { itemCard1, itemCard2, itemCard3, itemCard4, itemCard5, itemCard6 })
                control.Visible = false;

            var positions = new[]
            {
                new Point(25, 205), new Point(245, 205), new Point(465, 205),
                new Point(25, 345), new Point(245, 345), new Point(465, 345),
                new Point(25, 485), new Point(245, 485), new Point(465, 485), new Point(25, 625)
            };

            for (int index = 0; index < items.Length; index++)
            {
                var card = new MenuItemCard(items[index]) { Location = positions[index] };
                card.ItemSelected += delegate(object sender, EventArgs args)
                {
                    var selected = sender as MenuItemCard;
                    if (selected != null) Text = selected.ItemName + " selected · sample order";
                };
                newOrderPanel.Controls.Add(card);
                card.BringToFront();
            }
        }

        private void AddPaymentQr()
        {
            var qrTitle = new Label
            {
                AutoSize = true,
                Text = "GCash · demo QR",
                Location = new Point(385, 210),
                Font = new Font("Segoe UI Semibold", 10F),
                ForeColor = Color.FromArgb(209, 57, 14)
            };
            var qr = new DemoPaymentQrControl { Location = new Point(390, 245), Size = new Size(160, 160) };
            var note = new Label
            {
                AutoSize = true,
                Text = "Sample code only · no payment is sent",
                Location = new Point(352, 410),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(96, 106, 102)
            };
            paymentPanel.Controls.Add(qr);
            paymentPanel.Controls.Add(qrTitle);
            paymentPanel.Controls.Add(note);
            qr.BringToFront();
            qrTitle.BringToFront();
            note.BringToFront();
        }

        private void PreviewAction_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;
            button.Text = "Updated in preview ✓";
            button.Enabled = false;
            Text = "Preview action recorded";
        }

        private void PlaceholderNavigation_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;
            SelectScreen(Convert.ToInt32(button.Tag));
        }

        private void NewOrder_Click(object sender, EventArgs e)
        {
            SelectScreen(1);
        }

        private void ShowPayment_Click(object sender, EventArgs e)
        {
            SelectScreen(2);
        }

        private void SendToKitchen_Click(object sender, EventArgs e)
        {
            SelectScreen(3);
        }

        private void CancelOrder_Click(object sender, EventArgs e)
        {
            SelectScreen(0);
        }

        private void ConfirmPayment_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sample payment recorded. A receipt preview is shown on this screen.", "KitchenLink preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SelectScreen(0);
        }

        private void OpenKitchenQueue_Click(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SelectScreen(3);
        }

        private void SignOut_Click(object sender, LinkLabelLinkClickedEventArgs e)
        {
            UserSession.SignOut();
            Close();
        }

        private void SelectScreen(int index)
        {
            string pageName = index == 0 ? "dashboardPage" : index == 1 ? "newOrderPage" : index == 2 ? "paymentPage" : index == 3 ? "kitchenPage" : index == 4 ? "readyPage" : index == 5 ? "menuPage" : "reportsPage";
            foreach (TabPage page in screenTabs.TabPages)
                if (page.Name == pageName) { screenTabs.SelectedTab = page; break; }
            foreach (Control control in sidebarPanel.Controls)
            {
                var button = control as Button;
                if (button == null || !(button.Tag is int)) continue;
                bool selected = (int)button.Tag == index;
                button.BackColor = selected ? Color.FromArgb(255, 235, 222) : Color.White;
                button.ForeColor = selected ? Color.FromArgb(209, 57, 14) : Color.FromArgb(61, 70, 66);
            }
        }

        private void sidebarPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bar12_Paint(object sender, PaintEventArgs e)
        {
            var bar = sender as Panel;
            if (bar == null || bar.Width < 3) return;
            using (var highlight = new Pen(Color.FromArgb(95, Color.White), 1F))
                e.Graphics.DrawLine(highlight, 1, 1, bar.Width - 2, 1);
        }
    }
}
