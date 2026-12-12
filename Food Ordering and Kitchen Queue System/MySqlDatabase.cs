using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using MySqlConnector;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    /// <summary>Local MySQL connection configuration protected with the current Windows user's DPAPI key.</summary>
    internal static class MySqlDatabase
    {
        private sealed class Settings
        {
            public string Host;
            public string User;
            public string Password;
        }

        private static string SettingsPath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FoodOrderingKitchenQueue", "mysql.dat"); }
        }

        public static bool IsConfigured { get { return File.Exists(SettingsPath); } }

        public static void ClearSettings()
        {
            if (File.Exists(SettingsPath)) File.Delete(SettingsPath);
        }

        public static void ImportLegacyData()
        {
            string appData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FoodOrderingKitchenQueue");
            using (var connection = OpenConnection())
            using (var transaction = connection.BeginTransaction())
            {
                using (var check = new MySqlCommand("SELECT COUNT(*) FROM app_settings WHERE setting_key = 'legacy_xml_import_v1'", connection, transaction))
                    if (Convert.ToInt32(check.ExecuteScalar()) > 0) return;

                ImportAccounts(Path.Combine(appData, "accounts.xml"), connection, transaction);
                ImportMenu(Path.Combine(appData, "menu.xml"), connection, transaction);
                ImportOrders(Path.Combine(appData, "orders.xml"), connection, transaction);
                using (var mark = new MySqlCommand("INSERT INTO app_settings (setting_key, setting_value) VALUES ('legacy_xml_import_v1', @value)", connection, transaction))
                {
                    mark.Parameters.AddWithValue("@value", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
                    mark.ExecuteNonQuery();
                }
                transaction.Commit();
            }
        }

        private static void ImportAccounts(string path, MySqlConnection connection, MySqlTransaction transaction)
        {
            if (!File.Exists(path)) return;
            foreach (XElement element in XDocument.Load(path).Root.Elements("Account"))
            {
                using (var command = new MySqlCommand("INSERT IGNORE INTO staff_accounts (username, full_name, role, password_salt, password_hash, password_iterations) VALUES (@username, @full_name, @role, @salt, @hash, 120000)", connection, transaction))
                {
                    command.Parameters.AddWithValue("@username", (string)element.Attribute("Username"));
                    command.Parameters.AddWithValue("@full_name", (string)element.Attribute("FullName"));
                    command.Parameters.AddWithValue("@role", (string)element.Attribute("Role"));
                    command.Parameters.AddWithValue("@salt", Convert.FromBase64String((string)element.Attribute("Salt")));
                    command.Parameters.AddWithValue("@hash", Convert.FromBase64String((string)element.Attribute("Hash")));
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void ImportMenu(string path, MySqlConnection connection, MySqlTransaction transaction)
        {
            if (!File.Exists(path)) return;
            foreach (XElement element in XDocument.Load(path).Root.Elements("Item"))
            {
                if (String.Equals((string)element.Attribute("Name"), "Iced Tea", StringComparison.OrdinalIgnoreCase)) continue;
                using (var command = new MySqlCommand("INSERT IGNORE INTO menu_items (item_id, name, category, price, is_available, thumbnail_file, description) VALUES (@id, @name, @category, @price, @available, @thumbnail, @description)", connection, transaction))
                {
                    command.Parameters.AddWithValue("@id", (string)element.Attribute("Id"));
                    command.Parameters.AddWithValue("@name", (string)element.Attribute("Name"));
                    command.Parameters.AddWithValue("@category", (string)element.Attribute("Category"));
                    command.Parameters.AddWithValue("@price", Decimal.Parse((string)element.Attribute("Price"), CultureInfo.InvariantCulture));
                    command.Parameters.AddWithValue("@available", Boolean.Parse((string)element.Attribute("Available")));
                    command.Parameters.AddWithValue("@thumbnail", (string)element.Attribute("Thumbnail") ?? "");
                    command.Parameters.AddWithValue("@description", (string)element.Attribute("Description") ?? "");
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void ImportOrders(string path, MySqlConnection connection, MySqlTransaction transaction)
        {
            if (!File.Exists(path)) return;
            foreach (XElement element in XDocument.Load(path).Root.Elements("Order"))
            {
                int number = Int32.Parse((string)element.Attribute("Number"), CultureInfo.InvariantCulture);
                using (var command = new MySqlCommand("INSERT IGNORE INTO orders (order_number, created_at, order_type, destination, customer_name, started_by, special_instructions, status, discount_rate, payment_channel, payment_method, paid_by, paid_at) VALUES (@number, @created, @type, @destination, @customer, @started, @instructions, @status, @discount, @channel, @method, @paid_by, @paid_at)", connection, transaction))
                {
                    command.Parameters.AddWithValue("@number", number);
                    command.Parameters.AddWithValue("@created", MySqlDate((string)element.Attribute("CreatedAt")));
                    command.Parameters.AddWithValue("@type", (string)element.Attribute("OrderType") ?? "Dine-in");
                    command.Parameters.AddWithValue("@destination", (string)element.Attribute("Destination") ?? "");
                    command.Parameters.AddWithValue("@customer", (string)element.Attribute("CustomerName") ?? "");
                    command.Parameters.AddWithValue("@started", (string)element.Attribute("StartedBy") ?? "Staff");
                    command.Parameters.AddWithValue("@instructions", (string)element.Attribute("Instructions") ?? "");
                    command.Parameters.AddWithValue("@status", (string)element.Attribute("Status") ?? "Draft");
                    command.Parameters.AddWithValue("@discount", Decimal.TryParse((string)element.Attribute("DiscountRate"), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal rate) ? rate : 0m);
                    string channel = (string)element.Attribute("PaymentChannel");
                    string method = (string)element.Attribute("PaymentMethod");
                    string paidBy = (string)element.Attribute("PaidBy");
                    command.Parameters.AddWithValue("@channel", String.IsNullOrEmpty(channel) ? (object)DBNull.Value : channel);
                    command.Parameters.AddWithValue("@method", String.IsNullOrEmpty(method) ? (object)DBNull.Value : method);
                    command.Parameters.AddWithValue("@paid_by", String.IsNullOrEmpty(paidBy) ? (object)DBNull.Value : paidBy);
                    string paidAt = (string)element.Attribute("PaidAt");
                    command.Parameters.AddWithValue("@paid_at", String.IsNullOrWhiteSpace(paidAt) ? (object)DBNull.Value : MySqlDate(paidAt));
                    if (command.ExecuteNonQuery() == 0) continue;
                }
                int lineNumber = 0;
                foreach (XElement line in element.Elements("Item"))
                {
                    using (var command = new MySqlCommand("INSERT INTO order_lines (order_number, line_number, item_name, unit_price, quantity) VALUES (@number, @line, @name, @price, @quantity)", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@number", number);
                        command.Parameters.AddWithValue("@line", lineNumber++);
                        command.Parameters.AddWithValue("@name", (string)line.Attribute("Name"));
                        command.Parameters.AddWithValue("@price", Decimal.Parse((string)line.Attribute("UnitPrice"), CultureInfo.InvariantCulture));
                        command.Parameters.AddWithValue("@quantity", Int32.Parse((string)line.Attribute("Quantity"), CultureInfo.InvariantCulture));
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        private static DateTime MySqlDate(string value)
        {
            DateTime date = DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            return DateTime.SpecifyKind(date, DateTimeKind.Unspecified);
        }

        public static MySqlConnection OpenConnection()
        {
            Settings settings = ReadSettings();
            var builder = new MySqlConnectionStringBuilder
            {
                Server = settings.Host,
                Port = 3306,
                Database = "smacks_bistro",
                UserID = settings.User,
                Password = settings.Password,
                ConnectionTimeout = 5,
                SslMode = MySqlSslMode.None,
                AllowUserVariables = false,
                PersistSecurityInfo = false
            };
            var connection = new MySqlConnection(builder.ConnectionString);
            connection.Open();
            return connection;
        }

        public static void SaveSettings(string host, string user, string password)
        {
            if (String.IsNullOrWhiteSpace(host)) throw new ArgumentException("Enter the MySQL server address.", "host");
            if (String.IsNullOrWhiteSpace(user)) throw new ArgumentException("Enter the MySQL username.", "user");
            if (String.IsNullOrEmpty(password)) throw new ArgumentException("Enter the MySQL password.", "password");
            byte[] plain = Encoding.UTF8.GetBytes((host.Trim()) + "\n" + user.Trim() + "\n" + password);
            byte[] encrypted = ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser);
            string directory = Path.GetDirectoryName(SettingsPath);
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(SettingsPath, encrypted);
            Array.Clear(plain, 0, plain.Length);
        }

        private static Settings ReadSettings()
        {
            if (!File.Exists(SettingsPath)) throw new InvalidOperationException("MySQL is not configured. Complete the database connection setup first.");
            byte[] encrypted = File.ReadAllBytes(SettingsPath);
            byte[] plain = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
            try
            {
                string[] values = Encoding.UTF8.GetString(plain).Split(new[] { '\n' }, 3);
                if (values.Length != 3) throw new InvalidDataException("The saved MySQL connection settings are incomplete.");
                return new Settings { Host = values[0], User = values[1], Password = values[2] };
            }
            finally { Array.Clear(plain, 0, plain.Length); }
        }
    }
}
