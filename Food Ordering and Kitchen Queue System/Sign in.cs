using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class Sign : Form
    {
        public Sign()
        {
            InitializeComponent();
            LoadRestaurantLogo();
            radioButton1.Checked = true;
            adminRole.CheckedChanged += Role_CheckedChanged;
            radioButton1.CheckedChanged += Role_CheckedChanged;
            kitchenRole.CheckedChanged += Role_CheckedChanged;
            signInButton.Click -= ContinueToPreview_Click;
            signInButton.Click += ContinueToPreview_Click;
            button1.Click += ContinueToPreview_Click;
            roleAdminCard.Click += delegate { SelectRole(StaffRole.AdminManager); };
            designerLabel8.Click += delegate { SelectRole(StaffRole.AdminManager); };
            designerLabel9.Click += delegate { SelectRole(StaffRole.AdminManager); };
            panel1.Click += delegate { SelectRole(StaffRole.Cashier); };
            label1.Click += delegate { SelectRole(StaffRole.Cashier); };
            label2.Click += delegate { SelectRole(StaffRole.Cashier); };
            roleKitchenCard.Click += delegate { SelectRole(StaffRole.KitchenStaff); };
            designerLabel12.Click += delegate { SelectRole(StaffRole.KitchenStaff); };
            designerLabel13.Click += delegate { SelectRole(StaffRole.KitchenStaff); };
            AcceptButton = signInButton;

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
                Size = new Size(34, passwordTextBox.Height - 4),
                Location = new Point(passwordTextBox.Right - 38, passwordTextBox.Top + 2),
                Cursor = Cursors.Hand
            };
            passwordVisibility.FlatAppearance.BorderSize = 0;
            passwordVisibility.Paint += delegate(object sender, PaintEventArgs e)
            {
                bool hidden = passwordTextBox.UseSystemPasswordChar;
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Color iconColor = Color.FromArgb(96, 106, 102);
                float centerX = passwordVisibility.ClientSize.Width / 2f;
                float centerY = passwordVisibility.ClientSize.Height / 2f;
                var eye = new RectangleF(centerX - 8f, centerY - 5f, 16f, 10f);
                using (var pen = new Pen(iconColor, 1.5f))
                using (var pupil = new SolidBrush(iconColor))
                {
                    e.Graphics.DrawEllipse(pen, eye);
                    e.Graphics.FillEllipse(pupil, centerX - 2f, centerY - 2f, 4f, 4f);
                    if (hidden)
                        e.Graphics.DrawLine(pen, centerX - 9f, centerY + 8f, centerX + 9f, centerY - 8f);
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
            Controls.Add(passwordVisibility);
            passwordVisibility.BringToFront();

            var createAccountLink = new LinkLabel
            {
                Text = "Create an account",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(button1.Left, button1.Bottom + 10),
                Size = new Size(button1.Width, 26),
                Font = new Font("Segoe UI Semibold", 10F),
                LinkColor = Color.FromArgb(209, 57, 14),
                ActiveLinkColor = Color.FromArgb(242, 76, 19)
            };
            createAccountLink.Click += CreateAccount_Click;
            Controls.Add(createAccountLink);
            createAccountLink.BringToFront();
        }

        private void ContinueToPreview_Click(object sender, EventArgs e)
        {
            StaffRole role = SelectedRole();
            UserAccount account;
            try
            {
                account = AccountStore.Authenticate(usernameTextBox.Text, passwordTextBox.Text, role);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (account == null)
            {
                MessageBox.Show(this, "We couldn't sign you in with those details. Check your username, password, and selected role.", "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void CreateAccount_Click(object sender, EventArgs e)
        {
            using (var form = new CreateAccountForm(SelectedRole()))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    usernameTextBox.Text = form.CreatedUsername;
                    passwordTextBox.Clear();
                    SelectRole(form.CreatedRole);
                    MessageBox.Show(this, "Account created. You can now sign in with your username and password.", "Account ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    passwordTextBox.Focus();
                }
            }
        }

        private StaffRole SelectedRole()
        {
            if (adminRole.Checked) return StaffRole.AdminManager;
            if (kitchenRole.Checked) return StaffRole.KitchenStaff;
            return StaffRole.Cashier;
        }

        private void SelectRole(StaffRole role)
        {
            adminRole.Checked = role == StaffRole.AdminManager;
            radioButton1.Checked = role == StaffRole.Cashier;
            kitchenRole.Checked = role == StaffRole.KitchenStaff;
        }

        private void Role_CheckedChanged(object sender, EventArgs e)
        {
            var selected = sender as RadioButton;
            if (selected == null || !selected.Checked) return;
            if (selected != adminRole) adminRole.Checked = false;
            if (selected != radioButton1) radioButton1.Checked = false;
            if (selected != kitchenRole) kitchenRole.Checked = false;
        }

        private void designerLabel2_Click(object sender, EventArgs e)
        {

        }

        private void Sign_Load(object sender, EventArgs e)
        {
            LoadRestaurantLogo();
        }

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

        private void adminRole_CheckedChanged(object sender, EventArgs e)
        {
            Role_CheckedChanged(sender, e);
        }

        private void designerLabel2_Click_1(object sender, EventArgs e)
        {

        }
    }
}
