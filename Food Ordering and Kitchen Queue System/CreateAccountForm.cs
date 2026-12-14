using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public sealed class CreateAccountForm : Form
    {
        private static readonly Color Green = Color.FromArgb(0, 63, 35);
        private static readonly Color GreenLight = Color.FromArgb(11, 107, 66);
        private static readonly Color Gold = Color.FromArgb(232, 192, 108);
        private static readonly Color GoldDark = Color.FromArgb(200, 150, 58);
        private static readonly Color Cream = Color.FromArgb(246, 220, 174);

        private readonly TextBox fullName = new TextBox();
        private readonly TextBox username = new TextBox();
        private readonly TextBox password = new TextBox();
        private readonly TextBox confirmPassword = new TextBox();
        private readonly ComboBox role = new ComboBox();

        public string CreatedUsername { get; private set; }
        public StaffRole CreatedRole { get; private set; }

        public CreateAccountForm(StaffRole preferredRole)
        {
            Text = "Create staff account";
            ClientSize = new Size(460, 580);
            MinimumSize = MaximumSize = Size;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = false;
            BackColor = Color.FromArgb(250, 248, 245);
            Font = new Font("Segoe UI", 9.5F);
            DoubleBuffered = true;

            // Green header band
            var header = new Panel { Dock = DockStyle.Top, Height = 104, BackColor = Green };
            header.Paint += delegate (object sender, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = header.ClientRectangle;
                using (var bg = new LinearGradientBrush(r, Color.FromArgb(0, 88, 52), Color.FromArgb(0, 40, 24), 0f))
                    g.FillRectangle(bg, r);
                using (var pen = new Pen(Color.FromArgb(45, Gold), 1.5f))
                    g.DrawEllipse(pen, r.Width - 150, -90, 260, 260);
                using (var line = new LinearGradientBrush(new Rectangle(0, r.Height - 4, r.Width, 4), Gold, GoldDark, 0f))
                    g.FillRectangle(line, 0, r.Height - 4, r.Width, 4);
            };
            var title = new Label { Text = "Create your account", Font = new Font("Segoe UI Semibold", 20F), ForeColor = Color.White, BackColor = Color.Transparent, Location = new Point(30, 16), Size = new Size(400, 40) };
            var subhead = new Label { Text = "Choose the restaurant role for this account.", ForeColor = Cream, BackColor = Color.Transparent, Location = new Point(32, 60), Size = new Size(395, 24) };
            header.Controls.Add(title);
            header.Controls.Add(subhead);
            Controls.Add(header);

            AddField("Full name", fullName, 124);
            AddField("Username", username, 199);
            AddField("Role", role, 274);
            AddField("Password (at least 6 characters)", password, 349);
            AddField("Confirm password", confirmPassword, 424);
            password.UseSystemPasswordChar = true;
            confirmPassword.UseSystemPasswordChar = true;
            role.DropDownStyle = ComboBoxStyle.DropDownList;
            role.Items.AddRange(new object[] { "Admin / Manager", "Cashier", "Kitchen staff" });
            role.SelectedIndex = (int)preferredRole;

            var create = new Button
            {
                Text = "Create account",
                Location = new Point(30, 520),
                Size = new Size(195, 44),
                BackColor = Green,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 10.5F),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            create.FlatAppearance.BorderSize = 0;
            create.FlatAppearance.MouseOverBackColor = GreenLight;
            create.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 45, 26);
            create.Click += Create_Click;

            var cancel = new Button
            {
                Text = "Cancel",
                Location = new Point(235, 520),
                Size = new Size(190, 44),
                DialogResult = DialogResult.Cancel,
                BackColor = Color.White,
                ForeColor = Green,
                Font = new Font("Segoe UI Semibold", 10.5F),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            cancel.FlatAppearance.BorderColor = Green;
            cancel.FlatAppearance.BorderSize = 2;
            cancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 242, 236);

            Controls.Add(create);
            Controls.Add(cancel);
            ApplyRoundedRegion(create, 10);
            ApplyRoundedRegion(cancel, 10);
            AcceptButton = create;
            CancelButton = cancel;
        }

        private void AddField(string caption, Control input, int top)
        {
            Controls.Add(new Label { Text = caption, Location = new Point(32, top), Size = new Size(390, 21), Font = new Font("Segoe UI Semibold", 9F), ForeColor = Green });

            var textBox = input as TextBox;
            if (textBox != null)
            {
                // Rounded input box that glows green when focused
                var box = new Panel { Location = new Point(30, top + 24), Size = new Size(395, 42), BackColor = BackColor };
                textBox.BorderStyle = BorderStyle.None;
                textBox.BackColor = Color.White;
                textBox.Font = new Font("Segoe UI", 10.5F);
                textBox.Left = 14;
                bool isPassword = textBox == password || textBox == confirmPassword;
                textBox.Width = box.Width - 28 - (isPassword ? 38 : 0);
                textBox.Top = (box.Height - textBox.Height) / 2;
                box.Controls.Add(textBox);
                if (isPassword) AddEyeButton(box, textBox);
                box.Paint += delegate (object sender, PaintEventArgs e)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    bool focused = textBox.Focused;
                    var rect = new Rectangle(0, 0, box.Width - 1, box.Height - 1);
                    using (var path = RoundedRect(rect, 9))
                    using (var fill = new SolidBrush(Color.White))
                    using (var pen = new Pen(focused ? GreenLight : Color.FromArgb(205, 200, 185), focused ? 2f : 1.5f))
                    {
                        e.Graphics.FillPath(fill, path);
                        e.Graphics.DrawPath(pen, path);
                    }
                };
                textBox.Enter += delegate { box.Invalidate(); };
                textBox.Leave += delegate { box.Invalidate(); };
                box.Click += delegate { textBox.Focus(); };
                Controls.Add(box);
                return;
            }

            input.Location = new Point(30, top + 24);
            input.Size = new Size(395, 34);
            input.Font = new Font("Segoe UI", 10.5F);
            var combo = input as ComboBox;
            if (combo != null)
            {
                combo.FlatStyle = FlatStyle.Flat;
                combo.BackColor = Color.White;
                combo.ForeColor = Green;
            }
            Controls.Add(input);
        }

        // Show / hide password eye icon inside a password box
        private static void AddEyeButton(Panel box, TextBox textBox)
        {
            var eyeButton = new Button
            {
                Text = "",
                AccessibleName = "Show password",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Size = new Size(34, 32),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            eyeButton.Location = new Point(box.Width - eyeButton.Width - 6, (box.Height - eyeButton.Height) / 2);
            eyeButton.FlatAppearance.BorderSize = 0;
            eyeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 238, 230);
            eyeButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(230, 228, 220);
            eyeButton.Paint += delegate (object sender, PaintEventArgs e)
            {
                bool hidden = textBox.UseSystemPasswordChar;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color iconColor = Color.FromArgb(96, 106, 102);
                float cx = eyeButton.ClientSize.Width / 2f;
                float cy = eyeButton.ClientSize.Height / 2f;
                using (var pen = new Pen(iconColor, 1.6f))
                using (var pupil = new SolidBrush(iconColor))
                {
                    e.Graphics.DrawEllipse(pen, new RectangleF(cx - 9f, cy - 6f, 18f, 12f));
                    e.Graphics.FillEllipse(pupil, cx - 2.5f, cy - 2.5f, 5f, 5f);
                    if (hidden) e.Graphics.DrawLine(pen, cx - 10f, cy + 9f, cx + 10f, cy - 9f);
                }
            };
            eyeButton.Click += delegate
            {
                textBox.UseSystemPasswordChar = !textBox.UseSystemPasswordChar;
                eyeButton.AccessibleName = textBox.UseSystemPasswordChar ? "Show password" : "Hide password";
                eyeButton.Invalidate();
                textBox.Focus();
                textBox.SelectionStart = textBox.TextLength;
            };
            box.Controls.Add(eyeButton);
            eyeButton.BringToFront();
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

        private void Create_Click(object sender, EventArgs e)
        {
            if (password.Text != confirmPassword.Text)
            {
                MessageBox.Show(this, "The passwords do not match.", "Create account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                confirmPassword.Focus();
                return;
            }

            string error;
            try
            {
                if (!AccountStore.Create(fullName.Text, username.Text, password.Text, (StaffRole)role.SelectedIndex, out error))
                {
                    MessageBox.Show(this, error, "Create account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The account could not be saved. " + exception.Message, "Create account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CreatedUsername = username.Text.Trim();
            CreatedRole = (StaffRole)role.SelectedIndex;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // CreateAccountForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "CreateAccountForm";
            this.Load += new System.EventHandler(this.CreateAccountForm_Load);
            this.ResumeLayout(false);

        }

        private void CreateAccountForm_Load(object sender, EventArgs e)
        {

        }
    }
}