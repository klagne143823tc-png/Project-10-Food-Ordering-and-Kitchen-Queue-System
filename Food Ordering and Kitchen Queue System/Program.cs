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
            try
            {
                using (MySqlDatabase.OpenConnection()) { }
            }
            catch (Exception exception)
            {
                MessageBox.Show("Could not connect to the Smacks Bistro MySQL database. Check that XAMPP MySQL is running and this Windows account has valid saved connection settings and permissions.\n\n" + exception.Message,
                    "Database connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                MySqlDatabase.ImportLegacyData();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Could not prepare the new_smacks_bistro database. Run database-schema.sql and database-user-setup-template.sql in SQLyog, then check the app database user's permissions.\n\n" + exception.Message,
                    "Database setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(new Sign());
        }
    }
}
