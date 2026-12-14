using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class Sign : Form
    {
        private static readonly Color Gold = Color.FromArgb(232, 192, 108);
        private static readonly Color GoldDark = Color.FromArgb(200, 150, 58);
        private static readonly Color Green = Color.FromArgb(0, 63, 35);
        private static readonly Color LoginBlue = Color.FromArgb(24, 24, 255);
        private static readonly Color LoginBlueHover = Color.FromArgb(0, 0, 205);

        public Sign()
        {
            InitializeComponent();
            DoubleBuffered = true;
            LoadRestaurantLogo();

            // Left panel: gradient, glow and gold divider are painted here.
            EnableDoubleBuffer(brandPanel);
            brandPanel.Paint += BrandPanel_Paint;
            brandPanel.Resize += delegate { brandPanel.Invalidate(); };

            // Right side: rounded input boxes.
            StyleInputBox(usernameBox, usernameTextBox, 16);
            StyleInputBox(passwordBox, passwordTextBox, 52);

            // Log in button (the same blue as before, now rounded with a hover effect).
            button1.BackColor = LoginBlue;
            button1.FlatAppearance.MouseOverBackColor = LoginBlueHover;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 0, 170);
            ApplyRoundedRegion(button1, 12);
            button1.Click += ContinueToPreview_Click;
            AcceptButton = button1;

            ApplyRoundedRegion(accentBar, 2);

            // Show / hide password (eye icon), placed inside the password box.
            var passwordVisibility = new Button
            {
                Name = "passwordVisibilityButton",
                Text = "",
                AccessibleName = "Show password",
                AccessibleDescription = "Show or hide the password",
                TabStop = true,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(96, 106, 102),
                Size = new Size(36, 34),
                Anchor = AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            passwordVisibility.Location = new Point(passwordBox.Width - 44, (passwordBox.Height - passwordVisibility.Height) / 2);
            passwordVisibility.FlatAppearance.BorderSize = 0;
            passwordVisibility.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 238, 230);
            passwordVisibility.Paint += delegate (object sender, PaintEventArgs e)
            {
                bool hidden = passwordTextBox.UseSystemPasswordChar;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color iconColor = Color.FromArgb(96, 106, 102);
                float centerX = passwordVisibility.ClientSize.Width / 2f;
                float centerY = passwordVisibility.ClientSize.Height / 2f;
                var eye = new RectangleF(centerX - 9f, centerY - 6f, 18f, 12f);
                using (var pen = new Pen(iconColor, 1.6f))
                using (var pupil = new SolidBrush(iconColor))
                {
                    e.Graphics.DrawEllipse(pen, eye);
                    e.Graphics.FillEllipse(pupil, centerX - 2.5f, centerY - 2.5f, 5f, 5f);
                    if (hidden)
                        e.Graphics.DrawLine(pen, centerX - 10f, centerY + 9f, centerX + 10f, centerY - 9f);
                }
            };
            passwordVisibility.Click += delegate
            {
                passwordTextBox.UseSystemPasswordChar = !passwordTextBox.UseSystemPasswordChar;
                passwordVisibility.Invalidate();
                passwordVisibility.AccessibleName = passwordTextBox.UseSystemPasswordChar ? "Show password" : "Hide password";
                passwordTextBox.Focus();
                passwordTextBox.SelectionStart = passwordTextBox.TextLength;
            };
            passwordBox.Controls.Add(passwordVisibility);
            passwordVisibility.BringToFront();

            var createAccountLink = new LinkLabel
            {
                Text = "Create an account",
                AutoSize = false,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(button1.Left, button1.Bottom + 16),
                Size = new Size(button1.Width, 28),
                Font = new Font("Segoe UI Semibold", 10.5F),
                LinkColor = Color.FromArgb(0, 63, 35),
                ActiveLinkColor = Color.FromArgb(11, 107, 66),
                LinkBehavior = LinkBehavior.AlwaysUnderline
            };
            createAccountLink.Click += CreateAccount_Click;
            Controls.Add(createAccountLink);
            createAccountLink.BringToFront();

            hintLabel.Top = createAccountLink.Bottom + 30;

            Paint += Sign_Paint;
        }

        // ---------------------------------------------------------------
        // Sign in
        // ---------------------------------------------------------------
        private void ContinueToPreview_Click(object sender, EventArgs e)
        {
            UserAccount account;
            try
            {
                account = AuthenticateAnyRole(usernameTextBox.Text, passwordTextBox.Text);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (account == null)
            {
                MessageBox.Show(this, "We couldn't sign you in with those details. Check your username and password.", "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                passwordTextBox.SelectAll();
                passwordTextBox.Focus();
                return;
            }

            UserSession.Current = account;
            Hide();
            using (var dashboard = new Dashboard()) dashboard.ShowDialog(this);
            UserSession.SignOut();
            passwordTextBox.Clear();
            Show();
        }

        // The role boxes are gone, so the role now comes from the account itself:
        // try each role until the account store recognises the username and password.
        private UserAccount AuthenticateAnyRole(string username, string password)
        {
            StaffRole[] roles = { StaffRole.AdminManager, StaffRole.Cashier, StaffRole.KitchenStaff };
            foreach (StaffRole role in roles)
            {
                UserAccount account = AccountStore.Authenticate(username, password, role);
                if (account != null) return account;
            }
            return null;
        }

        private void CreateAccount_Click(object sender, EventArgs e)
        {
            using (var form = new CreateAccountForm(StaffRole.Cashier))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    usernameTextBox.Text = form.CreatedUsername;
                    passwordTextBox.Clear();
                    MessageBox.Show(this, "Account created. You can now sign in with your username and password.", "Account ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    passwordTextBox.Focus();
                }
            }
        }

        private void Sign_Load(object sender, EventArgs e)
        {
            LoadRestaurantLogo();
        }

        // ---------------------------------------------------------------
        // Logo
        // ---------------------------------------------------------------
        private void LoadRestaurantLogo()
        {
            string logoPath = Path.Combine(Application.StartupPath, "Images", "snack-bistro-logo.png");
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || String.IsNullOrEmpty(Application.StartupPath) || !Directory.Exists(Path.Combine(Application.StartupPath, "Images")))
                logoPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Food Ordering and Kitchen Queue System", "Images", "snack-bistro-logo.png"));
            if (File.Exists(logoPath))
            {
                using (var source = Image.FromFile(logoPath))
                {
                    Image previous = restaurantLogoPictureBox.Image;
                    restaurantLogoPictureBox.Image = new Bitmap(source);
                    if (previous != null) previous.Dispose();
                }
            }
        }

        // ---------------------------------------------------------------
        // Look and feel
        // ---------------------------------------------------------------
        private void BrandPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = brandPanel.ClientRectangle;
            if (r.Width < 2 || r.Height < 2) return;

            using (var bg = new LinearGradientBrush(r, Color.FromArgb(0, 88, 52), Color.FromArgb(0, 36, 21), 90f))
                g.FillRectangle(bg, r);

            // Soft decorative rings
            using (var pen = new Pen(Color.FromArgb(45, Gold), 1.5f))
            {
                g.DrawEllipse(pen, -170, -150, 420, 420);
                g.DrawEllipse(pen, r.Width - 230, r.Height - 230, 420, 420);
                g.DrawEllipse(pen, -60, r.Height - 160, 220, 220);
            }

            // Warm glow behind the logo
            Rectangle logo = restaurantLogoPictureBox.Bounds;
            int cx = logo.Left + logo.Width / 2;
            int cy = logo.Top + logo.Height / 2;
            int glow = 200;
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(cx - glow, cy - glow, glow * 2, glow * 2);
                using (var pg = new PathGradientBrush(path))
                {
                    pg.CenterColor = Color.FromArgb(120, Gold);
                    pg.SurroundColors = new[] { Color.FromArgb(0, Gold) };
                    g.FillPath(pg, path);
                }
            }

            // Gold divider under the tagline
            var divider = new Rectangle((r.Width - 90) / 2, label4.Bottom + 12, 90, 4);
            using (var path = RoundedRect(divider, 2))
            using (var gb = new LinearGradientBrush(divider, Gold, GoldDark, 0f))
                g.FillPath(gb, path);
        }

        private void Sign_Paint(object sender, PaintEventArgs e)
        {
            // Subtle gold / green circles on the cream side
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var gold = new SolidBrush(Color.FromArgb(28, Gold)))
                g.FillEllipse(gold, ClientSize.Width - 190, -150, 340, 340);
            using (var green = new SolidBrush(Color.FromArgb(12, Green)))
                g.FillEllipse(green, brandPanel.Right + 150, ClientSize.Height - 150, 380, 380);
        }

        private void StyleInputBox(Panel box, TextBox textBox, int rightPadding)
        {
            box.BackColor = BackColor;
            EnableDoubleBuffer(box);

            textBox.BorderStyle = BorderStyle.None;
            textBox.BackColor = Color.White;
            textBox.Font = new Font("Segoe UI", 12F);
            textBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBox.Left = 16;
            textBox.Width = box.Width - 16 - rightPadding;
            textBox.Top = (box.Height - textBox.Height) / 2;

            box.Paint += delegate (object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, box.Width - 1, box.Height - 1);
                bool focused = textBox.Focused;
                using (var path = RoundedRect(rect, 10))
                using (var fill = new SolidBrush(Color.White))
                using (var pen = new Pen(focused ? Color.FromArgb(11, 107, 66) : Color.FromArgb(205, 200, 185), focused ? 2f : 1.5f))
                {
                    e.Graphics.FillPath(fill, path);
                    e.Graphics.DrawPath(pen, path);
                }
            };
            textBox.Enter += delegate { box.Invalidate(); };
            textBox.Leave += delegate { box.Invalidate(); };
            box.Click += delegate { textBox.Focus(); };
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            Action apply = delegate
            {
                if (control.Width < 2 || control.Height < 2) return;
                using (var path = RoundedRect(new Rectangle(0, 0, control.Width, control.Height), radius))
                    control.Region = new Region(path);
            };
            control.SizeChanged += delegate { apply(); };
            apply();
        }

        private static void EnableDoubleBuffer(Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(control, true, null);
        }
    }
}