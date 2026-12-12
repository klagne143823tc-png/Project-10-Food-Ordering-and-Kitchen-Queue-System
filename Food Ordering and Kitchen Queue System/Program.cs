using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (!MySqlDatabase.IsConfigured)
            {
                using (var setup = new DatabaseSetupForm())
                    if (setup.ShowDialog() != DialogResult.OK) return;
            }
            else
            {
                try { using (MySqlDatabase.OpenConnection()) { } }
                catch (Exception exception)
                {
                    MessageBox.Show("Could not connect to the Smacks Bistro database. Reopen the database setup or check that XAMPP MySQL is running.\n\n" + exception.Message,
                        "Database connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MySqlDatabase.ClearSettings();
                    using (var setup = new DatabaseSetupForm())
                        if (setup.ShowDialog() != DialogResult.OK) return;
                }
            }
            try
            {
                MySqlDatabase.ImportLegacyData();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Could not prepare the Smacks Bistro database. Run database-schema.sql and database-user-setup-template.sql in SQLyog, then check the app database user's permissions.\n\n" + exception.Message,
                    "Database setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(new Sign());
        }
    }
}
