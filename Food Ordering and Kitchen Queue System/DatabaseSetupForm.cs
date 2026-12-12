using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    internal sealed class DatabaseSetupForm : Form
    {
        private readonly TextBox host = new TextBox { Text = "127.0.0.1" };
        private readonly TextBox user = new TextBox { Text = "smacks_app" };
        private readonly TextBox password = new TextBox { UseSystemPasswordChar = true };
        private readonly Label status = new Label { AutoSize = true, ForeColor = Color.DarkSlateGray };

        public DatabaseSetupForm()
        {
            Text = "Smacks Bistro · Database setup";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(520, 360);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            var title = new Label { Text = "Connect to the restaurant database", Font = new Font("Segoe UI", 16F, FontStyle.Bold), AutoSize = true, Location = new Point(24, 22) };
            var description = new Label { Text = "MySQL user: smacks_app (not the database name). The database is smacks_bistro. The password is encrypted for this Windows user.", AutoSize = false, Size = new Size(470, 42), Location = new Point(26, 64) };
            AddField("Server", host, 118);
            AddField("Database user", user, 174);
            AddField("Password", password, 230);
            status.Location = new Point(26, 283);
            status.Size = new Size(470, 24);
            var connect = new Button { Text = "Connect", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(0, 62, 39), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(130, 38), Location = new Point(366, 308) };
            connect.FlatAppearance.BorderSize = 0;
            connect.Click += ConnectClick;
            Controls.AddRange(new Control[] { title, description, status, connect });
            AcceptButton = connect;
        }

        private void AddField(string label, TextBox box, int top)
        {
            Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(26, top) });
            box.Location = new Point(180, top - 3);
            box.Size = new Size(316, 27);
            Controls.Add(box);
        }

        private void ConnectClick(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(password.Text))
            {
                status.Text = "Enter the password for the smacks_app MySQL account.";
                return;
            }
            try
            {
                MySqlDatabase.SaveSettings(host.Text, user.Text, password.Text);
                using (var connection = MySqlDatabase.OpenConnection())
                using (var command = new MySqlCommand("SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'smacks_bistro' AND table_name IN ('staff_accounts','menu_items','orders','order_lines')", connection))
                {
                    if (Convert.ToInt32(command.ExecuteScalar()) != 4)
                        throw new InvalidOperationException("The smacks_bistro database is missing one or more required tables. Run database-schema.sql in SQLyog.");
                }
                password.Clear();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                password.Clear();
                var mysqlError = ex as MySqlException;
                status.Text = mysqlError != null
                    ? "MySQL error " + mysqlError.Number + ". Check account, password, grants, and schema."
                    : ex.Message;
                MySqlDatabase.ClearSettings();
            }
        }
    }
}
