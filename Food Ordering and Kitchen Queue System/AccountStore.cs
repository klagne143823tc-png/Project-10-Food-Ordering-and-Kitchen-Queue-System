using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using MySqlConnector;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public enum StaffRole { AdminManager, Cashier, KitchenStaff }

    public sealed class UserAccount
    {
        public string FullName { get; private set; }
        public string Username { get; private set; }
        public StaffRole Role { get; private set; }
        internal byte[] Salt { get; private set; }
        internal byte[] PasswordHash { get; private set; }

        internal UserAccount(string fullName, string username, StaffRole role, byte[] salt, byte[] hash)
        {
            FullName = fullName; Username = username; Role = role; Salt = salt; PasswordHash = hash;
        }
    }

    public static class UserSession
    {
        public static UserAccount Current { get; set; }
        public static void SignOut() { Current = null; }
    }

    public static class AccountStore
    {
        private static readonly int Iterations = 120000;
        public static bool HasAccounts
        {
            get
            {
                using (var connection = MySqlDatabase.OpenConnection())
                using (var command = new MySqlCommand("SELECT COUNT(*) FROM staff_accounts", connection))
                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        public static bool Create(string fullName, string username, string password, StaffRole role, out string error)
        {
            error = null;
            fullName = (fullName ?? "").Trim();
            username = (username ?? "").Trim();
            if (fullName.Length < 2) { error = "Enter your full name."; return false; }
            if (username.Length < 3 || username.Any(Char.IsWhiteSpace)) { error = "Choose a username with at least 3 characters and no spaces."; return false; }
            if (password == null || password.Length < 6) { error = "Use a password with at least 6 characters."; return false; }

            byte[] salt = new byte[16];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
            byte[] hash;
            using (var derive = new Rfc2898DeriveBytes(password, salt, Iterations)) hash = derive.GetBytes(32);
            try
            {
                using (var connection = MySqlDatabase.OpenConnection())
                using (var command = new MySqlCommand("INSERT INTO staff_accounts (username, full_name, role, password_salt, password_hash, password_iterations) VALUES (@username, @full_name, @role, @salt, @hash, @iterations)", connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@full_name", fullName);
                    command.Parameters.AddWithValue("@role", role.ToString());
                    command.Parameters.AddWithValue("@salt", salt);
                    command.Parameters.AddWithValue("@hash", hash);
                    command.Parameters.AddWithValue("@iterations", Iterations);
                    command.ExecuteNonQuery();
                }
                return true;
            }
            catch (MySqlException exception) when (exception.Number == 1062)
            {
                error = "That username is already in use.";
                return false;
            }
        }

        public static UserAccount Authenticate(string username, string password, StaffRole selectedRole)
        {
            if (String.IsNullOrWhiteSpace(username) || password == null) return null;
            UserAccount account;
            int iterations;
            using (var connection = MySqlDatabase.OpenConnection())
            using (var command = new MySqlCommand("SELECT full_name, username, role, password_salt, password_hash, password_iterations FROM staff_accounts WHERE username = @username LIMIT 1", connection))
            {
                command.Parameters.AddWithValue("@username", username.Trim());
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    StaffRole role;
                    if (!Enum.TryParse(reader.GetString(reader.GetOrdinal("role")), out role)) return null;
                    account = new UserAccount(reader.GetString(reader.GetOrdinal("full_name")), reader.GetString(reader.GetOrdinal("username")), role,
                        (byte[])reader["password_salt"], (byte[])reader["password_hash"]);
                    iterations = reader.GetInt32("password_iterations");
                }
            }
            if (account == null || account.Role != selectedRole) return null;
            byte[] candidate;
            using (var derive = new Rfc2898DeriveBytes(password, account.Salt, iterations)) candidate = derive.GetBytes(account.PasswordHash.Length);
            int difference = 0;
            for (int i = 0; i < candidate.Length; i++) difference |= candidate[i] ^ account.PasswordHash[i];
            return difference == 0 ? account : null;
        }

    }
}
