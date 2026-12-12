using System;
using System.Drawing;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public sealed class CreateAccountForm : Form
    {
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
            ClientSize = new Size(460, 540);
            MinimumSize = MaximumSize = Size;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = false;
            BackColor = Color.FromArgb(250, 248, 245);
            Font = new Font("Segoe UI", 9.5F);

            var header = new Label { Text = "Create your account", Font = new Font("Segoe UI Semibold", 20F), ForeColor = Color.FromArgb(33, 37, 34), Location = new Point(30, 24), Size = new Size(400, 40) };
            var subhead = new Label { Text = "Choose the restaurant role for this account.", ForeColor = Color.FromArgb(96, 106, 102), Location = new Point(32, 66), Size = new Size(395, 24) };
            Controls.Add(header); Controls.Add(subhead);

            AddField("Full name", fullName, 110);
            AddField("Username", username, 185);
            AddField("Role", role, 260);
            AddField("Password (at least 6 characters)", password, 335);
            AddField("Confirm password", confirmPassword, 410);
            password.UseSystemPasswordChar = true;
            confirmPassword.UseSystemPasswordChar = true;
            role.DropDownStyle = ComboBoxStyle.DropDownList;
            role.Items.AddRange(new object[] { "Admin / Manager", "Cashier", "Kitchen staff" });
            role.SelectedIndex = (int)preferredRole;

            var create = new Button { Text = "Create account", Location = new Point(30, 480), Size = new Size(195, 40), BackColor = Color.FromArgb(242, 76, 19), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            create.FlatAppearance.BorderSize = 0;
            create.Click += Create_Click;
            var cancel = new Button { Text = "Cancel", Location = new Point(235, 480), Size = new Size(190, 40), DialogResult = DialogResult.Cancel, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            Controls.Add(create); Controls.Add(cancel);
            AcceptButton = create; CancelButton = cancel;
        }

        private void AddField(string caption, Control input, int top)
        {
            Controls.Add(new Label { Text = caption, Location = new Point(32, top), Size = new Size(390, 21), Font = new Font("Segoe UI Semibold", 9F), ForeColor = Color.FromArgb(45, 49, 46) });
            input.Location = new Point(30, top + 24);
            input.Size = new Size(395, 34);
            input.Font = new Font("Segoe UI", 10F);
            Controls.Add(input);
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
    }
}
