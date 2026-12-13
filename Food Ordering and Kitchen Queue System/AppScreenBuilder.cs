using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    /// <summary>Builds the stand-alone pages used by the Visual Studio form previews.</summary>
    internal static class AppScreenBuilder
    {
        private static readonly Color Canvas = Color.FromArgb(250, 248, 245);
        private static readonly Color Green = Color.FromArgb(242, 76, 19);
        private static readonly Color BistroGreen = Color.FromArgb(0, 63, 35);
        private static readonly Color Ink = Color.FromArgb(26, 31, 29);
        private static readonly Color Muted = Color.FromArgb(96, 106, 102);
        private static readonly Color Line = Color.FromArgb(224, 221, 212);

        public static void Build(Form form, string page, decimal amountDue = 635.04m, string orderSummary = null, int orderNumber = 0)
        {
            form.SuspendLayout();
            form.Controls.Clear();
            form.BackColor = Canvas;
            form.Font = new Font("Segoe UI", 10F);
            form.ClientSize = new Size(1440, 900);
            form.MinimumSize = new Size(1180, 760);
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Text = "Food Ordering and Kitchen Queue | " + page;

            var sidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = BistroGreen, Padding = new Padding(22, 22, 18, 18) };
            form.Controls.Add(sidebar);
            Image sidebarLogoImage = LoadDetachedImage(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "snack-bistro-logo.png"));
            if (sidebarLogoImage != null)
            {
                var sidebarLogo = new PictureBox { Image = sidebarLogoImage, Location = new Point(14, 12), Size = new Size(194, 88), SizeMode = PictureBoxSizeMode.Zoom, BackColor = BistroGreen };
                sidebarLogo.Disposed += delegate { if (sidebarLogo.Image != null) sidebarLogo.Image.Dispose(); };
                sidebar.Controls.Add(sidebarLogo);
            }
            string[] links = { "Dashboard", "Order", "Kitchen queue", "Ready orders", "Menu", "Reports" };
            int visibleLinkIndex = 0;
            for (int i = 0; i < links.Length; i++)
            {
                if (!CanAccess(links[i])) continue;
                bool selected = links[i].Equals(page, StringComparison.OrdinalIgnoreCase) || (page == "Menu availability" && links[i] == "Menu");
                var nav = new Button { Text = links[i], TextAlign = ContentAlignment.MiddleLeft, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, selected ? FontStyle.Bold : FontStyle.Regular), ForeColor = selected ? BistroGreen : Color.White, BackColor = selected ? Color.FromArgb(244, 239, 218) : BistroGreen, Location = new Point(0, 112 + visibleLinkIndex * 58), Size = new Size(188, 48), Cursor = Cursors.Hand };
                nav.FlatAppearance.BorderSize = 0;
                string destination = links[i];
                nav.Click += delegate { Navigate(form, destination); };
                sidebar.Controls.Add(nav);
                visibleLinkIndex++;
            }
            var footer = new Panel { Dock = DockStyle.Bottom, Height = 112, BackColor = BistroGreen };
            sidebar.Controls.Add(footer);
            footer.Controls.Add(new Panel { BackColor = Color.FromArgb(67, 117, 91), Height = 1, Dock = DockStyle.Top });
            UserAccount signedInUser = UserSession.Current;
            AddLabel(footer, signedInUser == null ? "Ana Reyes" : signedInUser.FullName, 0, 10, 180, 25, 11F, Color.White, true);
            AddLabel(footer, signedInUser == null ? "Admin / Manager" : RoleTitle(signedInUser.Role), 0, 36, 180, 23, 9F, Color.FromArgb(209, 224, 215), false);
            var signOut = new Button { Text = "↪  Logout", Location = new Point(0, 67), Size = new Size(104, 34), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = BistroGreen, Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold), Cursor = Cursors.Hand, TextAlign = ContentAlignment.MiddleCenter };
            signOut.FlatAppearance.BorderColor = Color.White;
            signOut.FlatAppearance.BorderSize = 1;
            signOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(244, 239, 218);
            Action confirmSignOut = delegate
            {
                using (var dialog = new Form())
                {
                    dialog.Text = "Confirm log out";
                    dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                    dialog.StartPosition = FormStartPosition.CenterParent;
                    dialog.ClientSize = new Size(360, 145);
                    dialog.MinimizeBox = false;
                    dialog.MaximizeBox = false;
                    dialog.ShowInTaskbar = false;
                    dialog.BackColor = BistroGreen;

                    var message = new Label { Text = "Log out of your account?", Location = new Point(24, 22), Size = new Size(312, 34), Font = new Font("Segoe UI", 12F), ForeColor = Color.White, BackColor = BistroGreen, TextAlign = ContentAlignment.MiddleLeft };
                    var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(142, 82), Size = new Size(92, 38), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = BistroGreen, Font = new Font("Segoe UI", 9F), Cursor = Cursors.Hand };
                    cancel.FlatAppearance.BorderColor = BistroGreen;
                    cancel.FlatAppearance.BorderSize = 1;
                    var confirm = new Button { Text = "Log out", DialogResult = DialogResult.OK, Location = new Point(242, 82), Size = new Size(92, 38), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = BistroGreen, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
                    confirm.FlatAppearance.BorderColor = BistroGreen;
                    confirm.FlatAppearance.BorderSize = 1;
                    dialog.Controls.Add(message);
                    dialog.Controls.Add(cancel);
                    dialog.Controls.Add(confirm);
                    dialog.CancelButton = cancel;
                    dialog.AcceptButton = confirm;

                    if (dialog.ShowDialog(form) == DialogResult.OK) NavigateToSignIn(form);
                }
            };
            signOut.Click += delegate { confirmSignOut(); };
            footer.Controls.Add(signOut);

            var workspace = new Panel { Location = new Point(230, 0), Size = new Size(form.ClientSize.Width - 230, form.ClientSize.Height), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, BackColor = Canvas, Padding = new Padding(34, 22, 30, 24), AutoScroll = true };
            form.Controls.Add(workspace);
            var heading = new Panel { Location = new Point(0, 0), Size = new Size(1160, 90), BackColor = Canvas };
            workspace.Controls.Add(heading);
            AddLabel(heading, page, 0, 0, 740, 54, 27F, Ink, true);
            AddLabel(heading, Subtitle(page), 2, 53, 890, 27, 10F, Muted, false);

            if (page == "Dashboard") BuildDashboard(form, workspace);
            else if (page == "Kitchen queue") BuildKitchen(workspace);
            else if (page == "New order") BuildNewOrder(form, workspace);
            else if (page == "Menu availability") BuildMenu(workspace);
            else if (page == "Payment and receipt") BuildPayment(workspace, amountDue, orderSummary, orderNumber);
            else if (page == "Ready orders") BuildReady(workspace);
            else BuildReports(workspace);
            form.ResumeLayout(true);
        }

        private static string Subtitle(string page)
        {
            if (page == "Kitchen queue") return "Oldest order first. Tickets turn red when they pass the 12 minute target.";
            if (page == "Dashboard") return "Restaurant activity at a glance. Orders, kitchen progress and sales are updated from your records.";
            if (page == "New order") return "Choose menu items, review the order, then send it to the kitchen.";
            if (page == "Menu availability") return "Switch an item off when it runs out. It stays on the menu and can be switched back on.";
            if (page == "Payment and receipt") return "Record a payment and preview the customer receipt.";
            if (page == "Ready orders") return "Orders the kitchen has finished, waiting to be served or collected.";
            return "Paid sales · filtered by payment date and order type";
        }

        private static void Navigate(Form current, string destination)
        {
            if (!CanAccess(destination))
            {
                MessageBox.Show(current, "Your staff role does not have access to that screen.", "Screen access", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string page = destination == "Menu" ? "Menu availability" : destination;
            if (current.Text.EndsWith("| " + page, StringComparison.OrdinalIgnoreCase)) return;

            // Keep navigation in the existing window. Creating a new Form for each
            // click left a hidden window behind and built a FormClosed restoration
            // chain, which caused flicker and made repeated clicks appear to multiply tabs.
            Build(current, page);
        }

        private static void NavigateToSignIn(Form current)
        {
            UserSession.SignOut();
            // The sign-in form owns the dashboard dialog. Closing this dialog
            // returns directly to that existing sign-in window.
            current.Close();
        }

        private static bool CanAccess(string page)
        {
            UserAccount user = UserSession.Current;
            if (user == null || user.Role == StaffRole.AdminManager) return true;
            if (user.Role == StaffRole.Cashier)
                return page == "Dashboard" || page == "New order" || page == "Ready orders" || page == "Payment and receipt";
            return page == "Dashboard" || page == "Kitchen queue" || page == "Ready orders";
        }

        private static string RoleTitle(StaffRole role)
        {
            if (role == StaffRole.Cashier) return "Cashier";
            if (role == StaffRole.KitchenStaff) return "Kitchen staff";
            return "Admin / Manager";
        }

        private static void BuildDashboard(Form owner, Panel root)
        {
            var orders = RestaurantOrderStore.GetAll();
            var todayOrders = orders.Where(order => order.CreatedAt.Date == DateTime.Today).ToList();
            var paidToday = orders.Where(order => order.IsPaid && order.PaidAt.Value.Date == DateTime.Today).ToList();
            string[] titles = { "Orders today", "Sales today", "In kitchen", "Ready for handover" };
            string[] values =
            {
                todayOrders.Count.ToString(), paidToday.Sum(order => order.Total).ToString("₱#,##0.00"),
                orders.Count(order => order.Status == "New" || order.Status == "Accepted" || order.Status == "Preparing").ToString(),
                orders.Count(order => order.Status == "Ready").ToString()
            };
            for (int i = 0; i < titles.Length; i++)
            {
                var card = AddCard(root, 20 + i * 286, 103, 266, 110);
                AddLabel(card, titles[i], 18, 15, 230, 24, 10F, Muted, false);
                AddLabel(card, values[i], 18, 45, 230, 45, 20F, Ink, true);
            }

            var shortcuts = AddCard(root, 20, 235, 430, 240);
            AddLabel(shortcuts, "Quick actions", 22, 18, 360, 30, 17F, Ink, true);
            int shortcutY = 66;
            if (CanAccess("New order"))
            {
                var newOrder = AddButton(shortcuts, "Start a new order", 22, shortcutY, 380, 48, true);
                newOrder.Click += delegate { Navigate(owner, "New order"); };
                shortcutY += 58;
            }
            if (CanAccess("Kitchen queue"))
            {
                var kitchen = AddButton(shortcuts, "Open kitchen queue", 22, shortcutY, 380, 42, false);
                kitchen.Click += delegate { Navigate(owner, "Kitchen queue"); };
                shortcutY += 52;
            }
            if (CanAccess("Ready orders"))
            {
                var ready = AddButton(shortcuts, "Open ready orders", 22, shortcutY, 380, 42, false);
                ready.Click += delegate { Navigate(owner, "Ready orders"); };
            }

            var recent = AddCard(root, 470, 235, 660, 465);
            AddLabel(recent, "Recent orders", 22, 18, 360, 30, 17F, Ink, true);
            if (orders.Count == 0)
                AddLabel(recent, "Your saved orders will appear here after you create one.", 22, 66, 610, 42, 10F, Muted, false);
            else
            {
                int row = 64;
                foreach (RestaurantOrder order in orders.Take(8))
                {
                    AddLabel(recent, "#" + order.Number, 22, row, 86, 28, 10F, Ink, true);
                    AddLabel(recent, FormatOrderDestination(order), 112, row, 250, 28, 9F, Muted, false);
                    AddLabel(recent, order.Status + (order.IsPaid ? " · Paid" : " · Unpaid"), 370, row, 145, 28, 9F, order.Status == "Ready" ? Green : Muted, true);
                    AddLabel(recent, order.Total.ToString("₱#,##0.00"), 520, row, 112, 28, 9F, Ink, true, ContentAlignment.MiddleRight);
                    recent.Controls.Add(new Panel { BackColor = Line, Location = new Point(22, row + 31), Size = new Size(610, 1) });
                    row += 42;
                }
            }

            var note = AddCard(root, 20, 500, 430, 200);
            AddLabel(note, "Restaurant menu", 22, 18, 360, 30, 17F, Ink, true);
            FoodMenuItem[] menuItems = FoodMenuCatalog.GetAll();
            int available = menuItems.Count(item => item.IsAvailable);
            AddLabel(note, available + " of " + menuItems.Length + " menu items are available.", 22, 61, 380, 28, 10F, Muted, false);
            var manageMenu = AddButton(note, "Manage menu", 22, 112, 380, 42, false);
            manageMenu.Click += delegate { Navigate(owner, "Menu"); };
        }

        private static void BuildKitchen(Panel root)
        {
            var currentOrders = RestaurantOrderStore.GetAll().Where(order => order.Status == "New" || order.Status == "Accepted" || order.Status == "Preparing").OrderBy(order => order.CreatedAt).ToList();
            var countPills = new[]
            {
                AddPill(root, "New 0", 690, 15, Color.FromArgb(231, 239, 255), Color.FromArgb(34, 68, 148)),
                AddPill(root, "Accepted 0", 800, 15, Color.FromArgb(239, 232, 255), Color.FromArgb(91, 44, 159)),
                AddPill(root, "Preparing 0", 940, 15, Color.FromArgb(255, 242, 219), Color.FromArgb(145, 77, 18)),
                AddPill(root, "Ready 0", 1090, 15, Color.FromArgb(222, 243, 233), Color.FromArgb(9, 87, 65))
            };
            Action updateCounts = delegate
            {
                var all = RestaurantOrderStore.GetAll();
                countPills[0].Text = "New " + all.Count(order => order.Status == "New");
                countPills[1].Text = "Accepted " + all.Count(order => order.Status == "Accepted");
                countPills[2].Text = "Preparing " + all.Count(order => order.Status == "Preparing");
                countPills[3].Text = "Ready " + all.Count(order => order.Status == "Ready");
            };
            updateCounts();
            var orderAgeLabels = new Dictionary<Label, DateTime>();
            if (currentOrders.Count == 0)
                AddLabel(root, "No orders in the kitchen queue yet. New orders sent by the cashier will appear here.", 20, 116, 700, 60, 13F, Muted, false);
            for (int i = 0; i < currentOrders.Count; i++)
            {
                RestaurantOrder order = currentOrders[i];
                int x = 20 + (i % 3) * 385;
                int y = 112 + (i / 3) * 310;
                var card = AddCard(root, x, y, 360, 280);
                card.Controls.Add(new Panel { BackColor = order.Status == "Preparing" ? Color.FromArgb(225, 155, 57) : order.Status == "Accepted" ? Color.FromArgb(116, 75, 180) : Color.FromArgb(13, 111, 82), Location = new Point(0, 0), Size = new Size(5, 280) });
                AddLabel(card, "#" + order.Number, 20, 16, 150, 44, 24F, Ink, true);
                var orderAge = AddLabel(card, FormatOrderAge(order.CreatedAt), 185, 19, 150, 32, 12F, Muted, true, ContentAlignment.MiddleRight);
                orderAgeLabels[orderAge] = order.CreatedAt;
                AddLabel(card, FormatOrderDestination(order), 20, 61, 320, 25, 10F, Muted, false);
                var status = AddLabel(card, order.Status.ToUpperInvariant(), 20, 97, 150, 28, 9F, order.Status == "Preparing" ? Color.FromArgb(145, 77, 18) : BistroGreen, true);
                AddLabel(card, FormatOrderItems(order), 20, 132, 318, 76, 11F, Ink, false);
                if (!String.IsNullOrWhiteSpace(order.SpecialInstructions))
                    AddLabel(card, "Note: " + order.SpecialInstructions, 20, 191, 318, 24, 9F, Color.FromArgb(145, 77, 18), true);
                var action = AddButton(card, order.Status == "New" ? "Accept order" : order.Status == "Accepted" ? "Start preparing" : "Mark ready", 20, 220, 318, 42, true);
                action.Click += delegate
                {
                    RestaurantOrderStore.AdvanceKitchen(order.Number);
                    RestaurantOrder updated = RestaurantOrderStore.Get(order.Number);
                    if (updated == null || updated.Status == "Ready")
                    {
                        card.Dispose();
                        AddLabel(root, "Order #" + order.Number + " is ready for handover.", x + 10, y + 10, 330, 28, 10F, Green, true);
                    }
                    else
                    {
                        status.Text = updated.Status.ToUpperInvariant();
                        status.ForeColor = updated.Status == "Preparing" ? Color.FromArgb(145, 77, 18) : BistroGreen;
                        action.Text = updated.Status == "Accepted" ? "Start preparing" : "Mark ready";
                    }
                    updateCounts();
                };
            }
            var ageTimer = new Timer { Interval = 1000, Enabled = orderAgeLabels.Count > 0 };
            ageTimer.Tick += delegate
            {
                foreach (var entry in orderAgeLabels)
                    if (!entry.Key.IsDisposed) entry.Key.Text = FormatOrderAge(entry.Value);
            };
            root.Disposed += delegate { ageTimer.Stop(); ageTimer.Dispose(); };
        }

        private static string FormatOrderAge(DateTime createdAt)
        {
            TimeSpan age = DateTime.Now - createdAt;
            if (age < TimeSpan.Zero) age = TimeSpan.Zero;
            return (int)age.TotalHours + "h " + age.Minutes + "m " + age.Seconds + "s";
        }

        private static void BuildReady(Panel root)
        {
            AddLabel(root, "Find an order", 620, 74, 160, 22, 9F, Muted, true);
            var search = new TextBox { Location = new Point(620, 99), Size = new Size(510, 38), Font = new Font("Segoe UI", 10F) };
            root.Controls.Add(search);
            var readyOrders = RestaurantOrderStore.GetAll().Where(order => order.Status == "Ready").OrderBy(order => order.CreatedAt).ToList();
            AddLabel(root, "Ready now · " + readyOrders.Count, 20, 105, 400, 32, 16F, Ink, true);
            var cards = new System.Collections.Generic.List<Panel>();
            if (readyOrders.Count == 0)
                AddLabel(root, "No ready orders. Orders marked ready by kitchen staff will appear here.", 20, 150, 700, 45, 11F, Muted, false);
            for (int i = 0; i < readyOrders.Count; i++)
            {
                RestaurantOrder order = readyOrders[i];
                int top = 150 + i * 190;
                var card = AddCard(root, 20, top, 700, 165);
                cards.Add(card);
                AddLabel(card, "#" + order.Number, 22, 16, 160, 42, 22F, Ink, true);
                AddLabel(card, FormatOrderDestination(order), 22, 57, 360, 24, 10F, Muted, false);
                var paymentBadge = AddPill(card, order.IsPaid ? "Paid · " + order.PaymentMethod : "Unpaid · " + order.Total.ToString("₱#,##0.00"), 480, 18, order.IsPaid ? Color.FromArgb(222, 243, 233) : Color.FromArgb(255, 235, 232), order.IsPaid ? Color.FromArgb(9, 87, 65) : Color.FromArgb(164, 44, 32));
                AddLabel(card, FormatOrderItems(order), 22, 88, 670, 32, 10F, Ink, false);
                var action = AddButton(card, order.IsPaid ? "Mark served" : "Take payment, then hand over", 22, 124, 420, 30, true);
                bool canTakePayment = UserSession.Current == null || UserSession.Current.Role != StaffRole.KitchenStaff;
                action.Enabled = order.IsPaid || canTakePayment;
                action.Click += delegate
                {
                    if (!order.IsPaid)
                    {
                        using (var payment = new Payment_Receipt(order)) payment.ShowDialog(root.FindForm());
                        RestaurantOrder updated = RestaurantOrderStore.Get(order.Number);
                        if (updated == null || !updated.IsPaid) return;
                        paymentBadge.Text = "Paid · " + updated.PaymentMethod;
                        action.Text = "Mark served";
                    }
                    RestaurantOrder current = RestaurantOrderStore.Get(order.Number);
                    if (current != null && current.IsPaid)
                    {
                        RestaurantOrderStore.MarkServed(order.Number);
                        card.Dispose();
                    }
                };
                var view = AddButton(card, "View order", 460, 124, 232, 30, false);
                view.Click += delegate { MessageBox.Show(root.FindForm(), FormatOrderItems(order) + (String.IsNullOrWhiteSpace(order.SpecialInstructions) ? "" : Environment.NewLine + "Note: " + order.SpecialInstructions), "Order #" + order.Number, MessageBoxButtons.OK, MessageBoxIcon.Information); };
            }
            var tables = AddCard(root, 740, 150, 390, 445);
            AddLabel(tables, "Tables", 22, 18, 300, 32, 17F, Ink, true);
            for (int i = 1; i <= 8; i++)
            {
                int column = (i - 1) % 2;
                int row = (i - 1) / 2;
                RestaurantOrder tableOrder = RestaurantOrderStore.GetAll().FirstOrDefault(order => order.OrderType == "Dine-in" && order.Destination.StartsWith("Table " + i, StringComparison.OrdinalIgnoreCase) && order.Status != "Served" && order.Status != "Cancelled");
                string tableState = tableOrder == null ? "Free" : "#" + tableOrder.Number + " · " + tableOrder.Status;
                Color background = tableState.Contains("Ready") ? Color.FromArgb(222, 243, 233) : tableState.Contains("New") ? Color.FromArgb(231, 239, 255) : tableState.Contains("Preparing") || tableState.Contains("Accepted") ? Color.FromArgb(255, 242, 219) : Color.FromArgb(250, 249, 245);
                var table = AddCard(tables, 20 + column * 168, 66 + row * 82, 155, 70, background);
                AddLabel(table, "Table " + i, 12, 8, 132, 23, 10F, Ink, true);
                AddLabel(table, tableState, 12, 34, 132, 23, 8F, Muted, false);
            }
            AddLabel(tables, "Served or collected today: " + RestaurantOrderStore.GetAll().Count(order => order.Status == "Served" && order.CreatedAt.Date == DateTime.Today), 22, 407, 330, 25, 9F, Muted, false);
            search.TextChanged += delegate
            {
                string query = search.Text.Trim();
                for (int index = 0; index < readyOrders.Count; index++)
                {
                    RestaurantOrder order = readyOrders[index];
                    cards[index].Visible = ("#" + order.Number).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 || order.CustomerName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 || order.Destination.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
                }
            };
        }

        private static void BuildNewOrder(Form owner, Panel root)
        {
            // Keep the search controls below the shared 90 px page header.
            AddLabel(root, "Find a dish", 8, 92, 220, 22, 9F, Muted, true);
            var search = new TextBox { Location = new Point(8, 116), Size = new Size(754, 39), Font = new Font("Segoe UI", 11F), ForeColor = Ink, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            root.Controls.Add(search);
            string[] categories = { "All", "Mains", "Soups", "Sides", "Snacks", "Desserts", "Drinks" };
            var categoryButtons = new Button[categories.Length];
            for (int i = 0; i < categories.Length; i++) categoryButtons[i] = AddPill(root, categories[i], 8 + i * 100, 166, Color.White, i == 0 ? BistroGreen : Ink);
            categoryButtons[0].FlatAppearance.BorderColor = BistroGreen;
            var flow = new Panel { Location = new Point(8, 214), Size = new Size(754, 570), BackColor = Canvas, AutoScroll = true, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            root.Controls.Add(flow);
            var items = SampleItems();
            var cards = new System.Collections.Generic.List<MenuItemCard>();
            foreach (var item in items)
            {
                var tile = new MenuItemCard(item) { Size = new Size(232, 232), Margin = Padding.Empty };
                flow.Controls.Add(tile);
                cards.Add(tile);
            }
            var cart = AddCard(root, 778, 116, 352, 683);
            var orderTitle = AddLabel(cart, "New order", 22, 18, 290, 36, 19F, Ink, true);
            UserAccount activeCashier = UserSession.Current;
            var startedBy = AddLabel(cart, "Started by " + (activeCashier == null ? "Cashier" : activeCashier.FullName) + " · just now", 22, 54, 300, 24, 9F, Muted, false);
            var typeButtons = new Button[3];
            string[] orderTypes = { "Dine-in", "Takeout", "Pickup" };
            for (int i = 0; i < orderTypes.Length; i++) typeButtons[i] = AddPill(cart, orderTypes[i], 20 + i * 100, 92, Color.White, i == 0 ? BistroGreen : Ink);
            typeButtons[0].FlatAppearance.BorderColor = BistroGreen;
            var destinationLabel = AddLabel(cart, "Table", 22, 145, 200, 28, 10F, Ink, true);
            var table = new ComboBox { Location = new Point(22, 176), Size = new Size(295, 36), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            var occupiedTables = new System.Collections.Generic.HashSet<string>(RestaurantOrderStore.GetAll()
                .Where(order => order.OrderType == "Dine-in" && order.Status != "Served" && order.Status != "Cancelled")
                .Select(order => order.Destination), StringComparer.OrdinalIgnoreCase);
            for (int tableNumber = 1; tableNumber <= 8; tableNumber++)
            {
                string tableName = "Table " + tableNumber;
                if (!occupiedTables.Contains(tableName)) table.Items.Add(tableName + " · free");
            }
            if (table.Items.Count > 0) table.SelectedIndex = 0;
            else table.Items.Add("No tables available");
            cart.Controls.Add(table);
            var customer = new TextBox { Location = new Point(22, 176), Size = new Size(295, 36), Font = new Font("Segoe UI", 10F), Visible = false };
            cart.Controls.Add(customer);
            RestaurantOrder currentOrder = null;
            bool orderLocked = false;
            int selectedOrderType = 0;
            Action refreshCart = null;
            for (int i = 0; i < typeButtons.Length; i++)
            {
                int selectedIndex = i;
                typeButtons[i].Click += delegate
                {
                    for (int buttonIndex = 0; buttonIndex < typeButtons.Length; buttonIndex++)
                    {
                        typeButtons[buttonIndex].BackColor = Color.White;
                        typeButtons[buttonIndex].ForeColor = buttonIndex == selectedIndex ? BistroGreen : Ink;
                        typeButtons[buttonIndex].FlatAppearance.BorderColor = buttonIndex == selectedIndex ? BistroGreen : Line;
                    }
                    selectedOrderType = selectedIndex;
                    bool dineIn = selectedIndex == 0;
                    table.Visible = dineIn;
                    customer.Visible = !dineIn;
                    destinationLabel.Text = dineIn ? "Table" : (selectedIndex == 1 ? "Takeout customer" : "Pickup customer");
                    if (currentOrder != null) table.Enabled = customer.Enabled = false;
                    refreshCart();
                };
            }
            AddLabel(cart, "Special instructions", 22, 217, 200, 23, 9F, Ink, true);
            var instructions = new TextBox { Location = new Point(22, 240), Size = new Size(295, 43), Font = new Font("Segoe UI", 9F), Multiline = true };
            cart.Controls.Add(instructions);
            var cartItems = new Panel { Location = new Point(22, 291), Size = new Size(296, 99), AutoScroll = true, BackColor = Color.White };
            cart.Controls.Add(cartItems);
            var subtotalValue = AddLabel(cart, "₱0.00", 210, 401, 105, 24, 10F, Ink, true, ContentAlignment.MiddleRight);
            AddLabel(cart, "Subtotal", 22, 401, 150, 24, 10F, Muted, false);
            var discountValue = AddLabel(cart, "₱0.00", 210, 429, 105, 22, 9F, BistroGreen, false, ContentAlignment.MiddleRight);
            AddLabel(cart, "Discount 10%", 22, 429, 150, 22, 9F, BistroGreen, false);
            var taxValue = AddLabel(cart, "₱0.00", 210, 453, 105, 22, 9F, Ink, false, ContentAlignment.MiddleRight);
            AddLabel(cart, "VAT 5%", 22, 453, 150, 22, 9F, Muted, false);
            var totalValue = AddLabel(cart, "₱0.00", 175, 486, 140, 36, 17F, Ink, true, ContentAlignment.MiddleRight);
            AddLabel(cart, "Total", 22, 486, 120, 36, 17F, Ink, true);
            var orderStatus = AddLabel(cart, "Choose menu items to begin.", 22, 529, 296, 28, 9F, Muted, false);
            var pay = AddButton(cart, "Take payment", 22, 568, 295, 48, true);
            var send = AddButton(cart, "Send to kitchen", 22, 624, 142, 42, false);
            var cancel = AddButton(cart, "Clear order", 175, 624, 142, 42, false);
            var quantities = new System.Collections.Generic.Dictionary<string, int>();
            var drinkSizes = new System.Collections.Generic.Dictionary<string, string>();
            decimal total = 0m;
            string receiptSummary = "";
            string currentCategory = "All";
            refreshCart = delegate
            {
                while (cartItems.Controls.Count > 0)
                {
                    Control oldRowControl = cartItems.Controls[0];
                    cartItems.Controls.RemoveAt(0);
                    oldRowControl.Dispose();
                }
                decimal subtotal = 0m;
                var text = new System.Text.StringBuilder();
                var receiptText = new System.Text.StringBuilder();
                foreach (var item in items)
                {
                    if (HasOptions(item))
                    {
                        foreach (string size in OptionNames(item))
                        {
                            string key = CartKey(item.Name, size);
                            int sizeQuantity;
                            if (!quantities.TryGetValue(key, out sizeQuantity) || sizeQuantity <= 0) continue;
                            decimal unitPrice = OptionPrice(item, size);
                            subtotal += unitPrice * sizeQuantity;
                            receiptText.Append(sizeQuantity).Append(" × ").Append(item.Name).Append(" (").Append(size).Append(")   ").AppendLine((unitPrice * sizeQuantity).ToString("₱#,##0.00"));
                            AddCartRow(item, key, size, unitPrice, sizeQuantity, text, cartItems, quantities, refreshCart);
                        }
                        continue;
                    }
                    int quantity;
                    if (!quantities.TryGetValue(item.Name, out quantity) || quantity <= 0) continue;
                    subtotal += item.Price * quantity;
                    receiptText.Append(quantity).Append(" × ").Append(item.Name).Append("   ").AppendLine((item.Price * quantity).ToString("₱#,##0.00"));
                    AddCartRow(item, item.Name, null, item.Price, quantity, text, cartItems, quantities, refreshCart);
                    text.Append(item.Name).AppendLine();
                }
                foreach (var card in cards)
                {
                    int selectedQuantity;
                    bool selected = quantities.TryGetValue(card.ItemName, out selectedQuantity) && selectedQuantity > 0;
                    FoodMenuItem cardItem = items.First(item => item.Name == card.ItemName);
                    if (HasOptions(cardItem))
                        selected = OptionNames(cardItem).Any(size => quantities.TryGetValue(CartKey(card.ItemName, size), out selectedQuantity) && selectedQuantity > 0);
                    card.SetSelected(selected);
                }
                receiptSummary = receiptText.ToString();
                if (!String.IsNullOrWhiteSpace(instructions.Text))
                    receiptSummary += "\r\nSpecial instructions: " + instructions.Text.Trim() + "\r\n";
                if (text.Length == 0)
                    cartItems.Controls.Add(new Label { Text = "Select a dish to add it to this order.", Location = new Point(0, 0), Size = new Size(285, 48), Font = new Font("Segoe UI", 9F), ForeColor = Muted, TextAlign = ContentAlignment.MiddleLeft });
                cartItems.AutoScrollMinSize = new Size(0, (text.Length == 0 ? 1 : cartItems.Controls.Count / 5) * 32);
                decimal discount = Math.Round(subtotal * RestaurantOrderStore.CustomerDiscountRate, 2, MidpointRounding.AwayFromZero);
                decimal vat = Math.Round((subtotal - discount) * 0.05m, 2, MidpointRounding.AwayFromZero);
                total = subtotal - discount + vat;
                subtotalValue.Text = subtotal.ToString("₱#,##0.00");
                discountValue.Text = "−" + discount.ToString("₱#,##0.00");
                taxValue.Text = vat.ToString("₱#,##0.00");
                totalValue.Text = total.ToString("₱#,##0.00");
                pay.Text = currentOrder != null && currentOrder.IsPaid ? "Payment recorded" : total == 0m ? "Add items to order" : "Pay " + total.ToString("₱#,##0.00");
                if (currentOrder != null && currentOrder.Status != "Draft") pay.Text = "Order sent to kitchen";
                bool hasDestination = selectedOrderType == 0
                    ? table.SelectedIndex >= 0 && table.SelectedItem.ToString() != "No tables available"
                    : !String.IsNullOrWhiteSpace(customer.Text);
                pay.Enabled = total > 0m && hasDestination && !orderLocked && (currentOrder == null || !currentOrder.IsPaid);
                // The kitchen button only works after the payment has been recorded.
                send.Enabled = total > 0m && hasDestination && currentOrder != null && currentOrder.IsPaid && currentOrder.Status == "Draft";
                foreach (Control control in cartItems.Controls)
                    if (control is Button) control.Enabled = !orderLocked;
            };
            customer.TextChanged += delegate { refreshCart(); };
            foreach (var card in cards)
            {
                string itemName = card.ItemName;
                card.ItemSelected += delegate
                {
                    if (orderLocked) return;
                    FoodMenuItem selectedItem = items.First(item => item.Name == itemName);
                    if (HasOptions(selectedItem))
                    {
                        string[] choices = OptionNames(selectedItem);
                        bool haloHalo = selectedItem.Name.Equals("Halo-halo", StringComparison.OrdinalIgnoreCase);
                        using (var sizeDialog = new Form { Text = haloHalo ? "Choose Halo-halo option" : "Choose drink size", FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, ClientSize = haloHalo ? new Size(390, 230) : new Size(300, 190), MaximizeBox = false, MinimizeBox = false })
                        {
                            var prompt = new Label { Text = "Select an option for " + itemName, Location = new Point(haloHalo ? 145 : 20, 24), Size = new Size(haloHalo ? 220 : 260, 34), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
                            PictureBox haloPhoto = null;
                            Image regularPhoto = null;
                            Image otherOptionPhoto = null;
                            if (haloHalo)
                            {
                                string imageFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                                string regularPath = Path.Combine(imageFolder, "halo-halo-regular.png");
                                string otherPath = Path.Combine(imageFolder, selectedItem.ThumbnailFile ?? "halo-halo.png");
                                regularPhoto = LoadDetachedImage(regularPath);
                                otherOptionPhoto = LoadDetachedImage(otherPath);
                                Image initialPhoto = regularPhoto ?? otherOptionPhoto;
                                if (initialPhoto != null)
                                {
                                    haloPhoto = new PictureBox { Location = new Point(20, 26), Size = new Size(108, 108), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White, Image = initialPhoto };
                                    sizeDialog.Controls.Add(haloPhoto);
                                }
                            }
                            var sizeChoice = new ComboBox { Location = new Point(haloHalo ? 145 : 20, 72), Size = new Size(haloHalo ? 220 : 260, 34), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
                            sizeChoice.Items.AddRange(choices.Select(option => option + " · " + OptionPrice(selectedItem, option).ToString("₱#,##0.00")).Cast<object>().ToArray());
                            sizeChoice.SelectedIndex = selectedItem.Name == "Halo-halo" ? 0 : 1;
                            if (haloHalo && haloPhoto != null)
                            {
                                sizeChoice.SelectedIndexChanged += delegate
                                {
                                    Image nextPhoto = sizeChoice.SelectedIndex == 0 ? regularPhoto : otherOptionPhoto;
                                    if (nextPhoto != null) haloPhoto.Image = nextPhoto;
                                };
                                sizeDialog.FormClosed += delegate
                                {
                                    if (regularPhoto != null && !Object.ReferenceEquals(regularPhoto, otherOptionPhoto)) regularPhoto.Dispose();
                                    if (otherOptionPhoto != null) otherOptionPhoto.Dispose();
                                };
                            }
                            var addSize = new Button { Text = "Add to order", DialogResult = DialogResult.OK, Location = new Point(haloHalo ? 240 : 155, haloHalo ? 160 : 120), Size = new Size(125, 38), BackColor = Green, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                            sizeDialog.Controls.Add(prompt); sizeDialog.Controls.Add(sizeChoice); sizeDialog.Controls.Add(addSize); sizeDialog.AcceptButton = addSize;
                            if (sizeDialog.ShowDialog(owner) != DialogResult.OK) return;
                            string size = choices[sizeChoice.SelectedIndex];
                            string key = CartKey(itemName, size);
                            int existing;
                            quantities.TryGetValue(key, out existing);
                            quantities[key] = existing + 1;
                            orderStatus.Text = itemName + " (" + size + ") added to the order.";
                        }
                    }
                    else
                    {
                        if (!quantities.ContainsKey(itemName)) quantities[itemName] = 0;
                        quantities[itemName]++;
                        orderStatus.Text = itemName + " added to the order.";
                    }
                    refreshCart();
                };
            }
            Action arrangeCards = delegate
            {
                flow.AutoScrollPosition = Point.Empty;   // this is the new line

                var visibleCards = cards.FindAll(card => card.Visible);
                const int cardWidth = 232;
                const int cardHeight = 232;
                const int horizontalGap = 16;
                const int verticalGap = 14;
                int columns = Math.Max(1, Math.Min(3, (flow.ClientSize.Width + horizontalGap) / (cardWidth + horizontalGap)));
                for (int rowStart = 0; rowStart < visibleCards.Count; rowStart += columns)
                {
                    int rowCount = Math.Min(columns, visibleCards.Count - rowStart);
                    int startX = 0;   // cards start at the left
                    int row = rowStart / columns;
                    for (int column = 0; column < rowCount; column++)
                        visibleCards[rowStart + column].Location = new Point(startX + column * (cardWidth + horizontalGap), row * (cardHeight + verticalGap));
                }
                int rowCountTotal = (visibleCards.Count + columns - 1) / columns;
                flow.AutoScrollMinSize = new Size(0, rowCountTotal == 0 ? 0 : rowCountTotal * cardHeight + (rowCountTotal - 1) * verticalGap);
            };


            flow.ClientSizeChanged += delegate { arrangeCards(); };
            Action<string> applyFilter = delegate (string category)
            {
                for (int cardIndex = 0; cardIndex < cards.Count; cardIndex++)
                {
                    var item = items[cardIndex];
                    bool matchesCategory = category == "All" || item.Category == category;
                    bool matchesSearch = String.IsNullOrWhiteSpace(search.Text) || item.Name.IndexOf(search.Text, StringComparison.OrdinalIgnoreCase) >= 0;
                    cards[cardIndex].Visible = matchesCategory && matchesSearch;
                }
                arrangeCards();
            };
            for (int i = 0; i < categoryButtons.Length; i++)
            {
                string selectedCategory = categories[i];
                categoryButtons[i].Click += delegate
                {
                    for (int buttonIndex = 0; buttonIndex < categoryButtons.Length; buttonIndex++)
                    {
                        bool selected = categories[buttonIndex] == selectedCategory;
                        categoryButtons[buttonIndex].BackColor = Color.White;
                        categoryButtons[buttonIndex].ForeColor = selected ? BistroGreen : Ink;
                        categoryButtons[buttonIndex].FlatAppearance.BorderColor = selected ? BistroGreen : Line;
                    }
                    currentCategory = selectedCategory;
                    applyFilter(currentCategory);
                };
            }
            search.TextChanged += delegate { applyFilter(currentCategory); };
            Func<RestaurantOrder> saveDraft = delegate
            {
                if (currentOrder != null) return currentOrder;
                var lines = new System.Collections.Generic.List<RestaurantOrderLine>();
                foreach (var item in items)
                {
                    int quantity;
                    if (HasOptions(item))
                    {
                        foreach (string size in OptionNames(item))
                        {
                            int sizeQuantity;
                            if (quantities.TryGetValue(CartKey(item.Name, size), out sizeQuantity) && sizeQuantity > 0)
                                lines.Add(new RestaurantOrderLine(item.Name + " (" + size + ")", OptionPrice(item, size), sizeQuantity));
                        }
                    }
                    else if (quantities.TryGetValue(item.Name, out quantity) && quantity > 0)
                        lines.Add(new RestaurantOrderLine(item.Name, item.Price, quantity));
                }
                string orderType = orderTypes[selectedOrderType];
                string destination = selectedOrderType == 0
                    ? (table.SelectedIndex < 0 || table.SelectedItem.ToString() == "No tables available" ? "" : table.SelectedItem.ToString().Split('·')[0].Trim())
                    : customer.Text.Trim();
                string customerName = selectedOrderType == 0 ? "" : destination;
                string cashierName = activeCashier == null ? "Cashier" : activeCashier.FullName;
                currentOrder = RestaurantOrderStore.Create(orderType, destination, customerName, cashierName, instructions.Text.Trim(), lines);
                orderTitle.Text = "Order #" + currentOrder.Number;
                startedBy.Text = "Started by " + cashierName + " · " + currentOrder.CreatedAt.ToShortTimeString();
                return currentOrder;
            };
            cancel.Click += delegate
            {
                if (currentOrder != null && currentOrder.Status == "Draft" && currentOrder.IsPaid)
                {
                    MessageBox.Show(owner, "Send the paid order to the kitchen before starting another order.", "Order paid", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (currentOrder != null && currentOrder.Status == "Draft") RestaurantOrderStore.Cancel(currentOrder.Number);
                currentOrder = null;
                orderLocked = false;
                quantities.Clear();
                table.Enabled = customer.Enabled = true;
                foreach (Button button in typeButtons) button.Enabled = true;
                orderTitle.Text = "New order";
                cancel.Text = "Clear order";
                send.Text = "Send to kitchen";
                orderStatus.Text = "Order cleared.";
                refreshCart();
            };
            send.Click += delegate
            {
                if (total <= 0m) return;
                if (currentOrder == null || !currentOrder.IsPaid)
                {
                    MessageBox.Show(owner, "Record the payment first. An order can only be sent to the kitchen after it has been paid.", "Payment required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (selectedOrderType == 0 && (table.SelectedIndex < 0 || table.SelectedItem.ToString() == "No tables available"))
                {
                    MessageBox.Show(owner, "No dine-in tables are available. Choose takeout or pickup, or try again after a table is free.", "No tables available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (selectedOrderType != 0 && String.IsNullOrWhiteSpace(customer.Text))
                {
                    MessageBox.Show(owner, "Enter a customer name before sending this order.", "Order details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    customer.Focus();
                    return;
                }
                try
                {
                    RestaurantOrderStore.SendToKitchen(currentOrder.Number);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(owner, "The order could not be sent. " + exception.Message, "Kitchen queue", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(owner, "Order #" + currentOrder.Number + " has been sent to the kitchen.", "Sent to kitchen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Navigate(owner, "Dashboard");

            };

                pay.Click += delegate
            {
                if (total <= 0m) return;
                if (selectedOrderType == 0 && (table.SelectedIndex < 0 || table.SelectedItem.ToString() == "No tables available"))
                {
                    MessageBox.Show(owner, "No dine-in tables are available. Choose takeout or pickup, or try again after a table is free.", "No tables available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (!table.Visible && String.IsNullOrWhiteSpace(customer.Text))
                {
                    MessageBox.Show(owner, "Enter a customer name for takeout or pickup.", "Order details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    customer.Focus();
                    return;
                }
                try
                {
                    saveDraft();
                    orderLocked = true;
                    table.Enabled = customer.Enabled = false;
                    foreach (Button button in typeButtons) button.Enabled = false;
                    refreshCart();
                    using (var payment = new Payment_Receipt(currentOrder)) payment.ShowDialog(owner);
                    currentOrder = RestaurantOrderStore.Get(currentOrder.Number);
                    if (currentOrder == null || !currentOrder.IsPaid)
                    {
                        if (currentOrder != null) RestaurantOrderStore.Cancel(currentOrder.Number);
                        currentOrder = null;
                        orderLocked = false;
                        table.Enabled = customer.Enabled = true;
                        foreach (Button button in typeButtons) button.Enabled = true;
                        orderTitle.Text = "New order";
                    }
                    else
                    {
                        orderStatus.Text = "Payment recorded for order #" + currentOrder.Number + ". Send it to the kitchen when ready.";
                        cancel.Text = "New order";
                    }
                    refreshCart();
                }
                catch (Exception exception)
                {
                    MessageBox.Show(owner, "Payment could not be opened. " + exception.Message, "Payment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            refreshCart();
            flow.VisibleChanged += delegate { arrangeCards(); };
            arrangeCards();
        }

        private static void BuildMenu(Panel root)
        {
            var list = AddCard(root, 20, 103, 590, 690);
            AddLabel(list, "All items", 22, 17, 250, 34, 18F, Ink, true);
            var items = FoodMenuCatalog.GetAll();
            int unavailableCount = 0;
            for (int itemIndex = 0; itemIndex < items.Length; itemIndex++)
                if (!items[itemIndex].IsAvailable) unavailableCount++;
            AddPill(list, unavailableCount + " unavailable now", 390, 14, Canvas, Ink);
            var search = new TextBox { Location = new Point(22, 61), Size = new Size(540, 38), Font = new Font("Segoe UI", 10F), ForeColor = Ink };
            list.Controls.Add(search);
            AddLabel(list, "ITEM", 22, 105, 170, 20, 8F, Muted, true);
            AddLabel(list, "CATEGORY", 196, 105, 85, 20, 8F, Muted, true);
            AddLabel(list, "PRICE", 292, 105, 82, 20, 8F, Muted, true);
            AddLabel(list, "STATUS", 390, 105, 100, 20, 8F, Muted, true);
            list.Controls.Add(new Panel { BackColor = Line, Location = new Point(22, 129), Size = new Size(536, 1) });
            var editor = AddCard(root, 625, 103, 525, 690);
            var editorTitle = AddLabel(editor, "Edit item", 22, 17, 330, 34, 18F, Ink, true);
            var addItem = AddButton(editor, "+ Add item", 365, 15, 150, 38, true);
            AddLabel(editor, "Changes apply to new orders only.", 22, 51, 440, 26, 10F, Muted, false);
            AddLabel(editor, "Name", 22, 101, 100, 24, 10F, Ink, true);
            var itemName = new TextBox { Location = new Point(22, 130), Size = new Size(500, 38), Font = new Font("Segoe UI", 10F) };
            editor.Controls.Add(itemName);
            AddLabel(editor, "Description", 22, 182, 130, 24, 10F, Ink, true);
            var description = new TextBox { Location = new Point(22, 211), Size = new Size(500, 66), Multiline = true, Font = new Font("Segoe UI", 10F) };
            editor.Controls.Add(description);
            AddLabel(editor, "Category", 22, 296, 100, 24, 10F, Ink, true);
            var category = new ComboBox { Location = new Point(22, 325), Size = new Size(220, 36), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            category.Items.AddRange(new object[] { "Mains", "Soups", "Sides", "Snacks", "Desserts", "Drinks" }); editor.Controls.Add(category);
            AddLabel(editor, "Price", 278, 296, 100, 24, 10F, Ink, true);
            var price = new TextBox { Location = new Point(278, 325), Size = new Size(244, 36), Font = new Font("Segoe UI", 10F) };
            editor.Controls.Add(price);
            AddLabel(editor, "Options on this item", 22, 390, 300, 28, 12F, Ink, true);
            AddPill(editor, "Size choice · Regular / Sharing (+₱90)", 22, 430, Color.FromArgb(250, 249, 245), Ink);
            AddPill(editor, "Spice level · Mild / Medium / Extra spicy", 22, 478, Color.FromArgb(250, 249, 245), Ink);
            AddPill(editor, "Add-ons · Egg (+₱15) / Extra rice (+₱45)", 22, 526, Color.FromArgb(250, 249, 245), Ink);
            var priceHistory = AddLabel(editor, "Price history", 22, 593, 490, 34, 9F, Muted, false);
            var save = AddButton(editor, "Save changes", 22, 636, 240, 40, true);
            var cancel = AddButton(editor, "Reset", 280, 636, 242, 40, false);
            var rowPriceLabels = new System.Collections.Generic.Dictionary<FoodMenuItem, Label>();
            var rowCategoryLabels = new System.Collections.Generic.Dictionary<FoodMenuItem, Label>();
            var rowButtons = new System.Collections.Generic.Dictionary<FoodMenuItem, Button>();
            var itemRows = new System.Collections.Generic.Dictionary<FoodMenuItem, System.Collections.Generic.List<Control>>();
            FoodMenuItem selectedItem = items.Length == 0 ? null : items[0];
            Action selectItem = delegate
            {
                if (selectedItem == null)
                {
                    editorTitle.Text = "Add menu item";
                    itemName.Clear(); description.Clear(); price.Clear(); category.SelectedIndex = -1;
                    priceHistory.Text = "Add a new item to your restaurant menu.";
                    return;
                }
                editorTitle.Text = "Edit item: " + selectedItem.Name;
                itemName.Text = selectedItem.Name;
                description.Text = selectedItem.Description;
                category.SelectedItem = selectedItem.Category;
                price.Text = selectedItem.Price.ToString("0.00");
                priceHistory.Text = "Current price · " + selectedItem.Price.ToString("₱#,##0.00") + " · Menu item";
            };
            for (int i = 0; i < items.Length; i++)
            {
                FoodMenuItem menuItem = items[i];
                int row = 137 + i * 48;
                var select = new Button { Text = menuItem.Name, Location = new Point(16, row), Size = new Size(170, 32), TextAlign = ContentAlignment.MiddleLeft, FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = Ink, Font = new Font("Segoe UI", 9F), Cursor = Cursors.Hand };
                select.FlatAppearance.BorderSize = 0;
                select.Click += delegate { selectedItem = menuItem; selectItem(); };
                list.Controls.Add(select);
                rowButtons[menuItem] = select;
                var categoryLabel = AddLabel(list, menuItem.Category, 190, row, 90, 32, 8F, Muted, false);
                rowCategoryLabels[menuItem] = categoryLabel;
                var rowPrice = AddLabel(list, menuItem.Price.ToString("₱#,##0.00"), 278, row, 104, 32, 8F, Ink, true, ContentAlignment.MiddleRight);
                rowPriceLabels[menuItem] = rowPrice;
                var toggle = new CheckBox { Text = menuItem.IsAvailable ? "Available" : "Off", Location = new Point(394, row + 3), Size = new Size(142, 27), Appearance = Appearance.Button, TextAlign = ContentAlignment.MiddleCenter, Checked = menuItem.IsAvailable, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8F, FontStyle.Bold), BackColor = menuItem.IsAvailable ? Color.FromArgb(222, 243, 233) : Color.FromArgb(234, 231, 219), ForeColor = menuItem.IsAvailable ? Color.FromArgb(9, 87, 65) : Muted, Cursor = Cursors.Hand };
                toggle.CheckedChanged += delegate
                {
                    menuItem.SetAvailability(toggle.Checked);
                    toggle.Text = toggle.Checked ? "Available" : "Off";
                    toggle.BackColor = toggle.Checked ? Color.FromArgb(222, 243, 233) : Color.FromArgb(234, 231, 219);
                    toggle.ForeColor = toggle.Checked ? Color.FromArgb(9, 87, 65) : Muted;
                };
                list.Controls.Add(toggle);
                var divider = new Panel { BackColor = Line, Location = new Point(22, row + 37), Size = new Size(536, 1) };
                list.Controls.Add(divider);
                itemRows[menuItem] = new System.Collections.Generic.List<Control> { select, categoryLabel, rowPrice, toggle, divider };
            }
            addItem.Click += delegate { selectedItem = null; selectItem(); itemName.Focus(); };
            search.TextChanged += delegate
            {
                string query = search.Text.Trim();
                foreach (var row in itemRows)
                {
                    bool visible = row.Key.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 || row.Key.Category.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
                    foreach (Control control in row.Value) control.Visible = visible;
                }
            };
            save.Click += delegate
            {
                decimal parsedPrice = 0m;
                string priceText = price.Text.Replace("₱", "").Trim();
                bool isFree = String.Equals(priceText, "Free", StringComparison.OrdinalIgnoreCase);
                bool validPrice = isFree || Decimal.TryParse(priceText, out parsedPrice);
                if (isFree) parsedPrice = 0m;
                if (String.IsNullOrWhiteSpace(itemName.Text) || category.SelectedItem == null ||
                    !validPrice || parsedPrice < 0)
                {
                    MessageBox.Show("Enter a name, choose a category, and enter a valid price or Free.", "Menu item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (selectedItem == null)
                {
                    try
                    {
                        FoodMenuCatalog.Add(itemName.Text, category.SelectedItem.ToString(), parsedPrice, description.Text);
                        AppScreenBuilder.Build(root.FindForm(), "Menu availability");
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(root.FindForm(), exception.Message, "Menu item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    return;
                }
                if (FoodMenuCatalog.GetAll().Any(item => item != selectedItem && String.Equals(item.Name, itemName.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("A menu item with that name already exists.", "Menu item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                selectedItem.SetName(itemName.Text);
                selectedItem.SetDescription(description.Text);
                selectedItem.SetPrice(parsedPrice);
                if (category.SelectedItem != null) selectedItem.SetCategory(category.SelectedItem.ToString());
                editorTitle.Text = "Edit item: " + selectedItem.Name;
                rowButtons[selectedItem].Text = selectedItem.Name;
                rowPriceLabels[selectedItem].Text = selectedItem.Price.ToString("₱#,##0.00");
                rowCategoryLabels[selectedItem].Text = selectedItem.Category;
                price.Text = selectedItem.Price.ToString("0.00");
                priceHistory.Text = "Price saved · " + selectedItem.Price.ToString("₱#,##0.00");
            };
            cancel.Click += delegate { selectItem(); };
            selectItem();
        }

        private static void BuildPayment(Panel root, decimal amountDue, string orderSummary, int orderNumber)
        {
            RestaurantOrder linkedOrder = orderNumber > 0 ? RestaurantOrderStore.Get(orderNumber) : null;
            var payment = AddCard(root, 0, 103, 625, 690);
            AddLabel(payment, "Take payment", 22, 18, 250, 34, 18F, Ink, true);
            AddLabel(payment, "Amount due", 365, 20, 95, 25, 10F, Muted, false);
            AddLabel(payment, amountDue.ToString("₱#,##0.00"), 460, 10, 145, 42, 20F, Ink, true, ContentAlignment.MiddleRight);
            AddLabel(payment, "Payment type", 22, 61, 200, 24, 10F, Ink, true);
            var walkInTab = AddButton(payment, "Walk-in", 22, 88, 282, 40, true);
            var onlineTab = AddButton(payment, "Online payment", 322, 88, 282, 40, false);
            AddLabel(payment, "Payment method", 22, 139, 200, 24, 10F, Ink, true);
            var cashMethod = AddButton(payment, "Cash", 22, 167, 136, 38, true);
            var cardMethod = AddButton(payment, "Card", 168, 167, 136, 38, false);
            var gcashMethod = AddButton(payment, "GCash", 322, 167, 136, 38, false);
            var mayaMethod = AddButton(payment, "Maya", 468, 167, 136, 38, false);
            var receivedTitle = AddLabel(payment, "Amount received", 22, 216, 200, 25, 10F, Ink, true);
            var received = new TextBox { Text = "700.00", Location = new Point(22, 244), Size = new Size(586, 50), Font = new Font("Segoe UI Semibold", 19F) };
            payment.Controls.Add(received);
            var change = AddCard(payment, 22, 315, 586, 68, Color.FromArgb(226, 241, 234));
            AddLabel(change, "Change due", 18, 22, 160, 30, 12F, Color.FromArgb(9, 87, 65), true);
            var changeAmount = AddLabel(change, "₱64.96", 400, 12, 160, 42, 21F, Color.FromArgb(9, 87, 65), true, ContentAlignment.MiddleRight);
            var qrTitle = AddLabel(payment, "Online payment · demo QR", 22, 216, 300, 26, 10F, Ink, true);
            var qr = new DemoPaymentQrControl { Location = new Point(22, 245), Size = new Size(116, 116) };
            qr.Visible = false;
            payment.Controls.Add(qr);
            var qrNote = AddLabel(payment, "Scan with the selected wallet app.\nDemo only · no money is moved.", 158, 270, 390, 56, 9F, Muted, false);
            qrNote.Visible = false;
            qrTitle.Visible = false;
            var paymentStatus = AddLabel(payment, "Cashier records a walk-in payment here.", 22, 394, 580, 25, 9F, Muted, false);
            var confirm = AddButton(payment, "Confirm payment", 22, 425, 586, 48, true);
            var providerNote = AddLabel(payment, "Online methods are demo records; connect a provider to accept live payments.", 22, 478, 580, 20, 8F, Muted, false);

            string method = "Cash";
            bool onlinePayment = false;
            Label receiptPayment = null;
            Action updateChange = delegate
            {
                decimal amountReceived;
                if (!Decimal.TryParse(received.Text.Replace("₱", "").Trim(), out amountReceived)) amountReceived = 0m;
                decimal difference = amountReceived - amountDue;
                if (difference >= 0m)
                {
                    changeAmount.Text = difference.ToString("₱#,##0.00");
                    paymentStatus.Text = "Cash received is enough for this order.";
                    paymentStatus.ForeColor = Muted;
                }
                else
                {
                    changeAmount.Text = "Short " + Math.Abs(difference).ToString("₱#,##0.00");
                    paymentStatus.Text = "Amount received is less than the amount due.";
                    paymentStatus.ForeColor = Color.FromArgb(183, 42, 31);
                }
            };
            received.TextChanged += delegate { updateChange(); };
            updateChange();
            Action updatePaymentChoice = delegate
            {
                walkInTab.BackColor = onlineTab.BackColor = Color.White;
                walkInTab.ForeColor = onlinePayment ? Ink : BistroGreen;
                onlineTab.ForeColor = onlinePayment ? BistroGreen : Ink;
                walkInTab.FlatAppearance.BorderColor = onlinePayment ? Line : BistroGreen;
                onlineTab.FlatAppearance.BorderColor = onlinePayment ? BistroGreen : Line;
                cashMethod.Visible = cardMethod.Visible = !onlinePayment;
                gcashMethod.Visible = mayaMethod.Visible = onlinePayment;
                bool isCash = method == "Cash";
                bool isWallet = method == "GCash" || method == "Maya";
                cashMethod.BackColor = cardMethod.BackColor = gcashMethod.BackColor = mayaMethod.BackColor = Color.White;
                cashMethod.ForeColor = isCash && !onlinePayment ? BistroGreen : Ink;
                cardMethod.ForeColor = method == "Card" && !onlinePayment ? BistroGreen : Ink;
                gcashMethod.ForeColor = method == "GCash" && onlinePayment ? BistroGreen : Ink;
                mayaMethod.ForeColor = method == "Maya" && onlinePayment ? BistroGreen : Ink;
                cashMethod.FlatAppearance.BorderColor = isCash && !onlinePayment ? BistroGreen : Line;
                cardMethod.FlatAppearance.BorderColor = method == "Card" && !onlinePayment ? BistroGreen : Line;
                gcashMethod.FlatAppearance.BorderColor = method == "GCash" && onlinePayment ? BistroGreen : Line;
                mayaMethod.FlatAppearance.BorderColor = method == "Maya" && onlinePayment ? BistroGreen : Line;
                bool cash = method == "Cash" && !onlinePayment;
                bool card = method == "Card" && !onlinePayment;
                receivedTitle.Visible = received.Visible = cash;
                change.Visible = cash;
                qr.Visible = qrTitle.Visible = qrNote.Visible = isWallet && onlinePayment;
                if (cash)
                {
                    change.Location = new Point(22, 315);
                    paymentStatus.Location = new Point(22, 394);
                    confirm.Location = new Point(22, 425);
                    providerNote.Location = new Point(22, 478);
                }
                else if (card)
                {
                    paymentStatus.Location = new Point(22, 226);
                    confirm.Location = new Point(22, 257);
                    providerNote.Location = new Point(22, 310);
                }
                else if (isWallet && onlinePayment)
                {
                    qrTitle.Location = new Point(22, 216);
                    qr.Location = new Point(22, 245);
                    qrNote.Location = new Point(158, 270);
                    paymentStatus.Location = new Point(22, 373);
                    confirm.Location = new Point(22, 404);
                    providerNote.Location = new Point(22, 457);
                }
                qrTitle.Text = method + " demo payment QR";
                if (isWallet && onlinePayment)
                {
                    string amountCode = amountDue.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
                    string qrOrder = orderNumber > 0 ? orderNumber.ToString() : "NEW";
                    qr.SetPayload("DEMO-" + (method == "GCash" ? "GCASH" : "MAYA") + "-" + qrOrder + "-" + amountCode);
                    qrNote.Text = "₱" + amountCode + (orderNumber > 0 ? " · Order #" + orderNumber : "") + "\nDemo only; scan shows payment details.";
                }
                paymentStatus.Text = cash ? "Cashier records walk-in cash and change." : card ? "Cashier records the card payment after terminal approval." : isWallet ? "Demo wallet payment only; confirm after checking the customer payment." : "Select a payment method.";
                paymentStatus.ForeColor = Muted;
                if (receiptPayment != null) receiptPayment.Text = "Payment · " + (onlinePayment ? "Online " : "Walk-in ") + method + " (pending)";
            };
            walkInTab.Click += delegate { onlinePayment = false; method = "Cash"; updatePaymentChoice(); };
            onlineTab.Click += delegate { onlinePayment = true; method = "GCash"; updatePaymentChoice(); };
            cashMethod.Click += delegate { method = "Cash"; updatePaymentChoice(); };
            cardMethod.Click += delegate { method = "Card"; updatePaymentChoice(); };
            gcashMethod.Click += delegate { method = "GCash"; updatePaymentChoice(); };
            mayaMethod.Click += delegate { method = "Maya"; updatePaymentChoice(); };
            updatePaymentChoice();
            confirm.Click += delegate
            {
                decimal amountReceived;
                Decimal.TryParse(received.Text.Replace("₱", "").Trim(), out amountReceived);
                if (!onlinePayment && method == "Cash" && amountReceived < amountDue)
                {
                    paymentStatus.Text = "Please enter the full amount received before confirming.";
                    paymentStatus.ForeColor = Color.FromArgb(183, 42, 31);
                    return;
                }
                confirm.Text = "Payment recorded ✓";
                confirm.Enabled = false;
                paymentStatus.Text = (onlinePayment ? "Online " : "Walk-in ") + method + " · sample payment recorded for " + amountDue.ToString("₱#,##0.00");
                paymentStatus.ForeColor = Color.FromArgb(9, 87, 65);
                if (receiptPayment != null) receiptPayment.Text = "Payment · " + (onlinePayment ? "Online " : "Walk-in ") + method + " · Paid";
                if (orderNumber > 0)
                {
                    UserAccount signedInCashier = UserSession.Current;
                    try
                    {
                        RestaurantOrderStore.RecordPayment(orderNumber, onlinePayment ? "Online" : "Walk-in", method, onlinePayment || method != "Cash" ? amountDue : amountReceived, signedInCashier == null ? "Cashier" : signedInCashier.FullName);
                    }
                    catch (Exception exception)
                    {
                        paymentStatus.Text = "Payment was not saved. " + exception.Message;
                        paymentStatus.ForeColor = Color.FromArgb(183, 42, 31);
                        confirm.Text = "Confirm payment";
                        confirm.Enabled = true;
                        return;
                    }
                    MessageBox.Show(root.FindForm(), "Payment of " + amountDue.ToString("₱#,##0.00") + " confirmed for order #" + orderNumber + ".", "Payment confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    root.FindForm().DialogResult = DialogResult.OK;
                    root.FindForm().Close();
                }
            };

            var receipt = AddCard(root, 650, 103, 480, 690);
            AddLabel(receipt, "Receipt preview", 22, 18, 350, 34, 18F, Ink, true);
            var paper = new Panel { BackColor = Color.FromArgb(255, 254, 249), BorderStyle = BorderStyle.FixedSingle, Location = new Point(32, 69), Size = new Size(414, 528), Padding = new Padding(20) };
            receipt.Controls.Add(paper);
            AddLabel(paper, "SMACKS BISTRO", 18, 18, 350, 28, 11F, Ink, true, ContentAlignment.MiddleCenter);
            AddLabel(paper, "Street address, City\nPhone · TIN 000-000-000-000", 18, 50, 350, 48, 9F, Muted, false, ContentAlignment.MiddleCenter);
            UserAccount cashier = UserSession.Current;
            string cashierName = cashier == null ? "Cashier" : cashier.FullName;
            string receiptHeader = linkedOrder == null
                ? "Order #1053 · Dine-in · Table 5\n29 Nov 2026 · Cashier: " + cashierName
                : "Order #" + linkedOrder.Number + " · " + FormatOrderDestination(linkedOrder) + "\n" + linkedOrder.CreatedAt.ToString("dd MMM yyyy · h:mm tt") + " · Cashier: " + linkedOrder.StartedBy;
            AddLabel(paper, receiptHeader, 20, 125, 350, 55, 9F, Ink, false);
            AddLabel(paper, FitReceiptLines(String.IsNullOrWhiteSpace(orderSummary) ? "2 × Pork Sisig   ₱440.00\n2 × Garlic Rice   ₱120.00\n1 × Calamansi Juice   ₱70.00" : orderSummary), 20, 205, 350, 105, 9F, Ink, false);
            var baseAmount = linkedOrder == null ? Math.Round(amountDue / (1.05m * (1m - RestaurantOrderStore.CustomerDiscountRate)), 2, MidpointRounding.AwayFromZero) : linkedOrder.Subtotal;
            var discountAmount = linkedOrder == null ? Math.Round(baseAmount * RestaurantOrderStore.CustomerDiscountRate, 2, MidpointRounding.AwayFromZero) : linkedOrder.Discount;
            var vatAmount = linkedOrder == null ? amountDue - (baseAmount - discountAmount) : linkedOrder.Vat;
            AddReceiptLine(paper, "Subtotal", baseAmount.ToString("₱#,##0.00"), 337);
            AddReceiptLine(paper, "Discount 10%", "−" + discountAmount.ToString("₱#,##0.00"), 367);
            AddReceiptLine(paper, "VAT 5%", vatAmount.ToString("₱#,##0.00"), 397);
            AddReceiptLine(paper, "TOTAL", amountDue.ToString("₱#,##0.00"), 432, true);
            string currentPayment = linkedOrder != null && linkedOrder.IsPaid ? "Payment · " + linkedOrder.PaymentChannel + " " + linkedOrder.PaymentMethod + " · Paid" : "Payment · Walk-in Cash (pending)";
            receiptPayment = AddLabel(paper, currentPayment, 20, 474, 360, 26, 9F, Ink, false);
            string printableHeader = receiptHeader;
            string printableItems = String.IsNullOrWhiteSpace(orderSummary)
                ? "2 × Pork Sisig   ₱440.00\n2 × Rice   ₱40.00\n1 × Calamansi Juice   ₱70.00"
                : orderSummary;
            decimal printableSubtotal = baseAmount;
            decimal printableDiscount = discountAmount;
            decimal printableVat = vatAmount;
            decimal printableTotal = amountDue;
            string printablePayment = currentPayment;
            var printReceipt = AddButton(receipt, "Print receipt", 22, 614, 200, 42, true);
            var saveReceiptPdf = AddButton(receipt, "Save as PDF", 232, 614, 214, 42, false);
            printReceipt.Click += delegate
            {
                PrintReceipt(root.FindForm(), printableHeader, printableItems, printableSubtotal, printableDiscount, printableVat, printableTotal, printablePayment, false);
            };
            saveReceiptPdf.Click += delegate
            {
                PrintReceipt(root.FindForm(), printableHeader, printableItems, printableSubtotal, printableDiscount, printableVat, printableTotal, printablePayment, true);
            };
        }

        private static void PrintReceipt(IWin32Window owner, string header, string items, decimal subtotal, decimal discount, decimal vat, decimal total, string payment, bool saveAsPdf)
        {
            using (var document = new PrintDocument())
            {
                document.DocumentName = "Restaurant receipt";
                document.DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);
                if (saveAsPdf)
                {
                    using (var dialog = new SaveFileDialog
                    {
                        Title = "Save receipt as PDF",
                        Filter = "PDF files (*.pdf)|*.pdf",
                        DefaultExt = "pdf",
                        AddExtension = true,
                        FileName = "receipt-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".pdf",
                        OverwritePrompt = true
                    })
                    {
                        if (dialog.ShowDialog(owner) != DialogResult.OK) return;
                        document.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                        if (!document.PrinterSettings.IsValid)
                        {
                            MessageBox.Show(owner, "Microsoft Print to PDF is not available. Enable it in Windows Features, then try again.", "PDF printer unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        document.PrinterSettings.PrintToFile = true;
                        document.PrinterSettings.PrintFileName = dialog.FileName;
                    }
                }
                else
                {
                    using (var dialog = new PrintDialog { Document = document, UseEXDialog = true, AllowSomePages = false, AllowSelection = false })
                        if (dialog.ShowDialog(owner) != DialogResult.OK) return;
                }

                document.PrintPage += delegate (object sender, PrintPageEventArgs args)
                {
                    using (var titleFont = new Font("Segoe UI", 15F, FontStyle.Bold))
                    using (var headingFont = new Font("Segoe UI", 10F, FontStyle.Bold))
                    using (var bodyFont = new Font("Segoe UI", 9F))
                    using (var totalFont = new Font("Segoe UI", 11F, FontStyle.Bold))
                    using (var brush = new SolidBrush(Color.Black))
                    using (var linePen = new Pen(Color.Gray, 0.7F))
                    {
                        float left = args.MarginBounds.Left;
                        float right = args.MarginBounds.Right;
                        float y = args.MarginBounds.Top;
                        args.Graphics.DrawString("SMACKS BISTRO", titleFont, brush, left, y);
                        y += 30;
                        args.Graphics.DrawString("Street address, City\nPhone · TIN 000-000-000-000", bodyFont, brush, left, y);
                        y += 48;
                        args.Graphics.DrawLine(linePen, left, y, right, y);
                        y += 10;
                        args.Graphics.DrawString(header ?? "Receipt", bodyFont, brush, new RectangleF(left, y, right - left, 60));
                        y += 68;
                        args.Graphics.DrawLine(linePen, left, y, right, y);
                        y += 12;
                        foreach (string itemLine in (items ?? "").Replace("\r", "").Split('\n'))
                        {
                            if (String.IsNullOrWhiteSpace(itemLine)) continue;
                            args.Graphics.DrawString(itemLine, bodyFont, brush, new RectangleF(left, y, right - left, 24));
                            y += 22;
                        }
                        y += 12;
                        args.Graphics.DrawLine(linePen, left, y, right, y);
                        y += 14;
                        DrawReceiptPrintLine(args.Graphics, "Subtotal", subtotal, bodyFont, brush, left, right, y); y += 25;
                        DrawReceiptPrintLine(args.Graphics, "Discount 10%", -discount, bodyFont, brush, left, right, y); y += 25;
                        DrawReceiptPrintLine(args.Graphics, "VAT 5%", vat, bodyFont, brush, left, right, y); y += 30;
                        DrawReceiptPrintLine(args.Graphics, "TOTAL", total, totalFont, brush, left, right, y); y += 38;
                        args.Graphics.DrawLine(linePen, left, y, right, y);
                        y += 14;
                        args.Graphics.DrawString(payment ?? "Payment pending", bodyFont, brush, left, y);
                        y += 30;
                        args.Graphics.DrawString("Thank you!", headingFont, brush, left, y);
                    }
                };
                try { document.Print(); }
                catch (Exception exception)
                {
                    MessageBox.Show(owner, "The receipt could not be printed. " + exception.Message, "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void DrawReceiptPrintLine(Graphics graphics, string label, decimal amount, Font font, Brush brush, float left, float right, float y)
        {
            graphics.DrawString(label, font, brush, left, y);
            string formattedAmount = amount.ToString("₱#,##0.00;−₱#,##0.00");
            SizeF size = graphics.MeasureString(formattedAmount, font);
            graphics.DrawString(formattedAmount, font, brush, right - size.Width, y);
        }

        private static void BuildReports(Panel root)
        {
            var export = AddButton(root, "Export CSV", 833, 15, 132, 38, false);
            var print = AddButton(root, "Print report", 980, 15, 150, 38, true);
            // The page heading panel is drawn over this corner, so bring the buttons to the front.
            export.BringToFront();
            print.BringToFront();
            var filter = AddCard(root, 20, 103, 1145, 90);
            AddLabel(filter, "From", 22, 12, 70, 22, 9F, Ink, true);
            var fromDate = new DateTimePicker { Location = new Point(22, 38), Size = new Size(180, 32), Font = new Font("Segoe UI", 9F), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-6) };
            filter.Controls.Add(fromDate);
            AddLabel(filter, "To", 222, 12, 50, 22, 9F, Ink, true);
            var toDate = new DateTimePicker { Location = new Point(222, 38), Size = new Size(180, 32), Font = new Font("Segoe UI", 9F), Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            filter.Controls.Add(toDate);
            AddLabel(filter, "Order type", 422, 12, 110, 22, 9F, Ink, true);
            var orderType = new ComboBox { Location = new Point(422, 38), Size = new Size(210, 32), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9F) };
            orderType.Items.AddRange(new object[] { "All order types", "Dine-in", "Takeout", "Pickup" }); orderType.SelectedIndex = 0; filter.Controls.Add(orderType);
            var today = AddPill(filter, "Today", 660, 31, Color.White, Ink);
            var lastSeven = AddPill(filter, "Last 7 days", 770, 31, Color.White, BistroGreen);
            var month = AddPill(filter, "This month", 910, 31, Color.White, Ink);
            lastSeven.FlatAppearance.BorderColor = BistroGreen;
            string[] titles = { "Total sales", "Paid orders", "Discounts given", "VAT collected" };
            var values = new Label[4];
            for (int i = 0; i < titles.Length; i++)
            {
                var stat = AddCard(root, 20 + i * 286, 212, 266, 110);
                AddLabel(stat, titles[i], 18, 15, 230, 24, 10F, Muted, false);
                values[i] = AddLabel(stat, "—", 18, 45, 230, 45, 18F, Ink, true);
            }
            var table = AddCard(root, 20, 342, 700, 445);
            AddLabel(table, "Sales by day", 22, 18, 250, 30, 17F, Ink, true);
            var grid = new DataGridView { Location = new Point(20, 65), Size = new Size(660, 355), BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Font = new Font("Segoe UI", 9F), EnableHeadersVisualStyles = false, ColumnHeadersHeight = 35 };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(247, 246, 242); grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted; grid.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 241, 234); grid.RowsDefaultCellStyle.SelectionForeColor = Ink;
            foreach (string header in new[] { "Date", "Orders", "Subtotal", "Discounts", "VAT", "Total" }) grid.Columns.Add(header, header);
            table.Controls.Add(grid);
            var activity = AddCard(root, 735, 342, 415, 445);
            AddLabel(activity, "Orders by type", 22, 18, 320, 30, 17F, Ink, true);
            var typeLines = new Label[3];
            string[] typeNames = { "Dine-in", "Takeout", "Pickup" };
            for (int index = 0; index < typeNames.Length; index++)
                typeLines[index] = AddLabel(activity, typeNames[index], 22, 66 + index * 34, 370, 25, 9F, Ink, false);
            AddLabel(activity, "Recent activity", 22, 184, 350, 28, 14F, Ink, true);
            var activityText = AddLabel(activity, "No paid orders in this date range.", 22, 222, 370, 205, 9F, Muted, false);

            IList<RestaurantOrder> reportOrders = new List<RestaurantOrder>();
            Action refresh = delegate
            {
                DateTime from = fromDate.Value.Date;
                DateTime to = toDate.Value.Date;
                string selectedType = orderType.SelectedIndex <= 0 ? "All order types" : orderType.SelectedItem.ToString();
                reportOrders = RestaurantOrderStore.GetAll()
                .Where(order => order.IsPaid && order.PaidAt.Value.Date >= from && order.PaidAt.Value.Date <= to && (selectedType == "All order types" || order.OrderType == selectedType))
                    .OrderBy(order => order.PaidAt.Value).ToList();
                values[0].Text = reportOrders.Sum(order => order.Total).ToString("₱#,##0.00");
                values[1].Text = reportOrders.Count.ToString();
                values[2].Text = reportOrders.Sum(order => order.Discount).ToString("₱#,##0.00");
                values[3].Text = reportOrders.Sum(order => order.Vat).ToString("₱#,##0.00");
                grid.Rows.Clear();
                foreach (var day in reportOrders.GroupBy(order => order.PaidAt.Value.Date).OrderBy(group => group.Key))
                {
                    decimal subtotal = day.Sum(order => order.Subtotal);
                    decimal discount = day.Sum(order => order.Discount);
                    decimal vat = day.Sum(order => order.Vat);
                    grid.Rows.Add(day.Key.ToString("ddd dd MMM"), day.Count(), subtotal.ToString("N2"), discount.ToString("N2"), vat.ToString("N2"), day.Sum(order => order.Total).ToString("N2"));
                }
                grid.Rows.Add("Total", reportOrders.Count, reportOrders.Sum(order => order.Subtotal).ToString("N2"), reportOrders.Sum(order => order.Discount).ToString("N2"), reportOrders.Sum(order => order.Vat).ToString("N2"), reportOrders.Sum(order => order.Total).ToString("N2"));
                for (int typeIndex = 0; typeIndex < typeNames.Length; typeIndex++)
                {
                    var matching = reportOrders.Where(order => order.OrderType == typeNames[typeIndex]).ToList();
                    int percent = reportOrders.Count == 0 ? 0 : (int)Math.Round(100m * matching.Count / reportOrders.Count);
                    typeLines[typeIndex].Text = typeNames[typeIndex] + "    " + matching.Count + " orders · " + percent + "%    " + matching.Sum(order => order.Total).ToString("₱#,##0.00");
                }
                var recentOrders = reportOrders.OrderByDescending(order => order.PaidAt.Value).Take(5).ToList();
                activityText.Text = recentOrders.Count == 0 ? "No paid orders in this date range." : String.Join(Environment.NewLine + Environment.NewLine, recentOrders.Select(order => "#" + order.Number + " · " + order.Status + " · " + (order.PaidBy ?? "Cashier") + " · " + order.PaidAt.Value.ToString("h:mm tt")));
            };
            fromDate.ValueChanged += delegate { refresh(); };
            toDate.ValueChanged += delegate { refresh(); };
            orderType.SelectedIndexChanged += delegate { refresh(); };
            today.Click += delegate { fromDate.Value = toDate.Value = DateTime.Today; };
            lastSeven.Click += delegate { fromDate.Value = DateTime.Today.AddDays(-6); toDate.Value = DateTime.Today; };
            month.Click += delegate { fromDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); toDate.Value = DateTime.Today; };
            export.Click += delegate
            {
                using (var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = "restaurant-sales-" + DateTime.Today.ToString("yyyy-MM-dd") + ".csv", Title = "Export sales report" })
                {
                    if (dialog.ShowDialog(root.FindForm()) != DialogResult.OK) return;
                    var csv = new System.Text.StringBuilder("Order,Date,Type,Customer or table,Subtotal,Discount,VAT,Total,Payment method,Cashier\r\n");
                    foreach (RestaurantOrder order in reportOrders)
                        csv.Append(order.Number).Append(',').Append(Csv(order.PaidAt.Value.ToString("s"))).Append(',').Append(Csv(order.OrderType)).Append(',').Append(Csv(FormatOrderDestination(order))).Append(',')
                            .Append(order.Subtotal.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)).Append(',').Append(order.Discount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)).Append(',').Append(order.Vat.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)).Append(',')
                            .Append(order.Total.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)).Append(',').Append(Csv(order.PaymentMethod)).Append(',').Append(Csv(order.PaidBy)).Append("\r\n");
                    File.WriteAllText(dialog.FileName, csv.ToString(), new System.Text.UTF8Encoding(true));
                    MessageBox.Show(root.FindForm(), "Report exported.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            print.Click += delegate
            {
                var document = new PrintDocument();
                document.DocumentName = "Restaurant sales report";
                int printIndex = 0;
                document.PrintPage += delegate (object sender, PrintPageEventArgs args)
                {
                    using (var font = new Font("Segoe UI", 10F))
                    using (var heading = new Font("Segoe UI", 16F, FontStyle.Bold))
                    using (var brush = new SolidBrush(Color.Black))
                    {
                        float y = 50;
                        args.Graphics.DrawString("Restaurant sales report", heading, brush, 50, y); y += 35;
                        args.Graphics.DrawString(fromDate.Value.ToShortDateString() + " to " + toDate.Value.ToShortDateString(), font, brush, 50, y); y += 30;
                        while (printIndex < reportOrders.Count)
                        {
                            RestaurantOrder order = reportOrders[printIndex++];
                            args.Graphics.DrawString("#" + order.Number + "  " + order.PaidAt.Value.ToString("g") + "  " + FormatOrderDestination(order) + "  Discount −" + order.Discount.ToString("₱#,##0.00") + "  Total " + order.Total.ToString("₱#,##0.00") + "  " + order.PaymentMethod, font, brush, 50, y);
                            y += 24;
                            if (y > args.MarginBounds.Bottom - 30)
                            {
                                args.HasMorePages = printIndex < reportOrders.Count;
                                return;
                            }
                        }
                    }
                };
                using (var dialog = new PrintDialog { Document = document, UseEXDialog = true })
                    if (dialog.ShowDialog(root.FindForm()) == DialogResult.OK) document.Print();
                document.Dispose();
            };
            refresh();
        }

        private static string Csv(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }

        private static void AddBar(Control parent, string name, string value, int x, int y, int width)
        {
            AddLabel(parent, name, x, y, 145, 24, 10F, Ink, false);
            AddLabel(parent, value, x + 145, y, 235, 24, 10F, Ink, true, ContentAlignment.MiddleRight);
            var track = new Panel { BackColor = Color.FromArgb(229, 227, 220), Location = new Point(x, y + 32), Size = new Size(380, 12) };
            var fill = new Panel { BackColor = Green, Dock = DockStyle.Left, Width = width };
            track.Controls.Add(fill); parent.Controls.Add(track);
        }

        private static void AddReceiptLine(Control parent, string caption, string amount, int y, bool emphasize = false)
        {
            AddLabel(parent, caption, 20, y, 230, 26, emphasize ? 10F : 9F, Ink, emphasize);
            AddLabel(parent, amount, 250, y, 130, 26, emphasize ? 10F : 9F, Ink, true, ContentAlignment.MiddleRight);
        }

        private static string FormatOrderDestination(RestaurantOrder order)
        {
            if (order == null) return "Order destination";
            string destination = order.OrderType == "Dine-in" ? order.Destination : order.CustomerName;
            return String.IsNullOrWhiteSpace(destination) ? order.OrderType : order.OrderType + " · " + destination;
        }

        private static string FormatOrderItems(RestaurantOrder order)
        {
            if (order == null || order.Items.Count == 0) return "No items";
            var summary = new System.Text.StringBuilder();
            foreach (RestaurantOrderLine item in order.Items)
                summary.Append(item.Quantity).Append(" × ").AppendLine(item.Name);
            return summary.ToString().TrimEnd();
        }

        private static string FitReceiptLines(string summary)
        {
            string[] lines = summary.Replace("\r", "").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length <= 6) return String.Join(Environment.NewLine, lines);
            var text = new System.Text.StringBuilder();
            for (int i = 0; i < 5; i++) text.AppendLine(lines[i]);
            text.Append("+ ").Append(lines.Length - 5).Append(" more items");
            return text.ToString();
        }

        private static FoodMenuItem[] SampleItems() { return FoodMenuCatalog.GetAll(); }

        private static bool HasOptions(FoodMenuItem item)
        {
            return item != null && ((item.Category == "Drinks" && item.Name.Equals("Calamansi Juice", StringComparison.OrdinalIgnoreCase)) ||
                item.Name.Equals("Halo-halo", StringComparison.OrdinalIgnoreCase));
        }

        private static string[] OptionNames(FoodMenuItem item)
        {
            return item.Name.Equals("Halo-halo", StringComparison.OrdinalIgnoreCase)
                ? new[] { "Regular", "Special", "Overload" }
                : new[] { "Small", "Medium", "Large" };
        }

        private static decimal OptionPrice(FoodMenuItem item, string option)
        {
            if (item.Name.Equals("Halo-halo", StringComparison.OrdinalIgnoreCase))
            {
                decimal multiplier = option == "Special" ? 1.5m : option == "Overload" ? 2m : 1m;
                return Math.Round(item.Price * multiplier, 2, MidpointRounding.AwayFromZero);
            }
            return DrinkPrice(item.Price, option);
        }

        private static Image LoadDetachedImage(string imagePath)
        {
            if (!File.Exists(imagePath)) return null;
            try
            {
                using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var source = Image.FromStream(stream, false, true))
                    return new Bitmap(source);
            }
            catch (ArgumentException) { return null; }
            catch (System.Runtime.InteropServices.ExternalException) { return null; }
            catch (IOException) { return null; }
        }

        private static string CartKey(string itemName, string size)
        {
            return itemName + "|" + size;
        }

        private static decimal DrinkPrice(decimal mediumPrice, string size)
        {
            decimal factor = size == "Small" ? 0.8m : size == "Large" ? 1.2m : 1m;
            return Math.Round(mediumPrice * factor, 2, MidpointRounding.AwayFromZero);
        }

        private static void AddCartRow(FoodMenuItem item, string key, string size, decimal unitPrice, int quantity, System.Text.StringBuilder text, Panel cartItems, System.Collections.Generic.Dictionary<string, int> quantities, Action refreshCart)
        {
            int rowY = text.Length == 0 ? 0 : cartItems.Controls.Count / 5 * 32;
            string displayName = size == null ? item.Name : item.Name + " " + size.Substring(0, 1);
            var itemLabel = new Label { Text = displayName, Location = new Point(0, rowY), Size = new Size(102, 29), Font = new Font("Segoe UI", 8F), ForeColor = Ink, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };
            var minus = new Button { Text = "−", Location = new Point(104, rowY + 2), Size = new Size(25, 25), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Green, BackColor = Color.White, Cursor = Cursors.Hand };
            var quantityLabel = new Label { Text = quantity.ToString(), Location = new Point(130, rowY), Size = new Size(28, 29), Font = new Font("Segoe UI", 8F, FontStyle.Bold), ForeColor = Ink, TextAlign = ContentAlignment.MiddleCenter };
            var plus = new Button { Text = "+", Location = new Point(159, rowY + 2), Size = new Size(25, 25), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Green, BackColor = Color.White, Cursor = Cursors.Hand };
            var lineAmount = new Label { Text = (unitPrice * quantity).ToString("₱#,##0.00"), Location = new Point(186, rowY), Size = new Size(103, 29), Font = new Font("Segoe UI", 8F, FontStyle.Bold), ForeColor = Ink, TextAlign = ContentAlignment.MiddleRight };
            minus.Click += delegate
            {
                int currentQuantity;
                if (!quantities.TryGetValue(key, out currentQuantity)) return;
                if (currentQuantity <= 1) quantities.Remove(key);
                else quantities[key] = currentQuantity - 1;
                refreshCart();
            };
            plus.Click += delegate
            {
                int currentQuantity;
                quantities.TryGetValue(key, out currentQuantity);
                quantities[key] = currentQuantity + 1;
                refreshCart();
            };
            cartItems.Controls.Add(itemLabel); cartItems.Controls.Add(minus); cartItems.Controls.Add(quantityLabel); cartItems.Controls.Add(plus); cartItems.Controls.Add(lineAmount);
            text.Append(key).AppendLine();
        }

        private static Panel AddCard(Control parent, int x, int y, int width, int height, Color? color = null)
        {
            var panel = new Panel { BackColor = color ?? Color.White, BorderStyle = BorderStyle.FixedSingle, Location = new Point(x, y), Size = new Size(width, height) };
            parent.Controls.Add(panel); return panel;
        }

        private static Label AddLabel(Control parent, string text, int x, int y, int width, int height, float size, Color color, bool bold, ContentAlignment alignment = ContentAlignment.MiddleLeft)
        {
            var label = new Label { Text = text, Location = new Point(x, y), Size = new Size(width, height), Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = color, BackColor = Color.Transparent, TextAlign = alignment };
            parent.Controls.Add(label); return label;
        }

        private static Button AddButton(Control parent, string text, int x, int y, int width, int height, bool primary)
        {
            var button = new Button { Text = text, Location = new Point(x, y), Size = new Size(width, height), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 10F), BackColor = Color.White, ForeColor = BistroGreen, Cursor = Cursors.Hand };
            button.FlatAppearance.BorderColor = BistroGreen; button.FlatAppearance.BorderSize = 1; parent.Controls.Add(button); return button;
        }

        private static Button AddPill(Control parent, string text, int x, int y, Color background, Color foreground)
        {
            var button = new Button { Text = text, Location = new Point(x, y), AutoSize = true, Height = 36, FlatStyle = FlatStyle.Flat, BackColor = background, ForeColor = foreground, Font = new Font("Segoe UI Semibold", 9F), Padding = new Padding(12, 0, 12, 0), Cursor = Cursors.Hand };
            button.FlatAppearance.BorderColor = Line; button.FlatAppearance.BorderSize = 1; parent.Controls.Add(button); return button;
        }
    }
}