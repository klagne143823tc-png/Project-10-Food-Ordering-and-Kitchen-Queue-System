using System;
using System.Collections.Generic;
using System.Linq;
using MySqlConnector;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    /// <summary>Shared menu whose edits and availability persist in the current Windows user profile.</summary>
    internal static class FoodMenuCatalog
    {
        private static readonly List<FoodMenuItem> items = new List<FoodMenuItem>
        {
            new FoodMenuItem("Pork Sisig", "Mains", 220m, true, "pork-sisig.png", "Chopped pork with onions and chili, served on a sizzling plate."),
            new FoodMenuItem("Chicken Adobo Rice", "Mains", 180m, true, "chicken-adobo-rice.png", "Chicken adobo served with steamed rice."),
            new FoodMenuItem("Beef Tapa Silog", "Mains", 195m, true, "beef-tapa-silog.png", "Beef tapa served with garlic rice and egg."),
            new FoodMenuItem("Sinigang na Baboy", "Soups", 260m, true, "sinigang-na-baboy.png", "Pork and vegetables in a sour tamarind broth."),
            new FoodMenuItem("Lumpia Shanghai", "Snacks", 120m, true, "lumpia-shanghai.png", "Crispy Filipino spring rolls."),
            new FoodMenuItem("Rice", "Sides", 20m, true, "garlic-rice.png", "Steamed rice."),
            new FoodMenuItem("Halo-halo", "Desserts", 130m, false, "halo-halo.png", "Shaved ice dessert with sweet toppings."),
            new FoodMenuItem("Leche Flan", "Desserts", 95m, true, "leche-flan.png", "Caramel custard dessert."),
            new FoodMenuItem("Calamansi Juice", "Drinks", 70m, true, "calamansi-juice.png", "Fresh calamansi juice."),
            new FoodMenuItem("Water", "Drinks", 0m, true, "free-water.png", "Complimentary drinking water.")
        };

        static FoodMenuCatalog()
        {
            LoadDatabaseMenu();
            foreach (FoodMenuItem item in items) item.Changed += ItemChanged;
        }

        public static FoodMenuItem[] GetAll()
        {
            return items.ToArray();
        }

        public static FoodMenuItem Add(string name, string category, decimal price, string description)
        {
            if (String.IsNullOrWhiteSpace(name)) throw new ArgumentException("A menu item name is required.", "name");
            if (price < 0m) throw new ArgumentOutOfRangeException("price");
            if (items.Any(existing => String.Equals(existing.Name, name.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("A menu item with that name already exists.");
            var item = new FoodMenuItem(name.Trim(), category, price, true, null, description, Guid.NewGuid().ToString("N"));
            item.Changed += ItemChanged;
            items.Add(item);
            Save();
            return item;
        }

        private static void ItemChanged(object sender, EventArgs e)
        {
            SaveItem((FoodMenuItem)sender);
        }

        private static void LoadDatabaseMenu()
        {
            var saved = new List<FoodMenuItem>();
            using (var connection = MySqlDatabase.OpenConnection())
            using (var command = new MySqlCommand("SELECT item_id, name, category, price, is_available, thumbnail_file, description FROM menu_items ORDER BY name", connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string name = reader.GetString(reader.GetOrdinal("name"));
                    if (String.Equals(name, "Iced Tea", StringComparison.OrdinalIgnoreCase)) continue;
                    saved.Add(new FoodMenuItem(name, reader.GetString(reader.GetOrdinal("category")), reader.GetDecimal(reader.GetOrdinal("price")), reader.GetBoolean(reader.GetOrdinal("is_available")),
                        reader.IsDBNull(reader.GetOrdinal("thumbnail_file")) ? null : reader.GetString(reader.GetOrdinal("thumbnail_file")),
                        reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString(reader.GetOrdinal("description")), reader.GetString(reader.GetOrdinal("item_id"))));
                }
            }

            if (saved.Count == 0)
            {
                foreach (FoodMenuItem item in items) SaveItem(item);
                return;
            }
            List<FoodMenuItem> defaults = items.ToList();
            items.Clear();
            foreach (FoodMenuItem stored in saved)
            {
                FoodMenuItem item = defaults.FirstOrDefault(candidate => candidate.Id == stored.Id) ??
                    defaults.FirstOrDefault(candidate => String.Equals(candidate.Name, stored.Name, StringComparison.OrdinalIgnoreCase));
                if (item == null) item = stored;
                else
                {
                    item.SetName(stored.Name);
                    item.SetCategory(stored.Category);
                    item.SetPrice(stored.Price);
                    item.SetAvailability(stored.IsAvailable);
                    item.SetDescription(stored.Description);
                    item.SetThumbnail(stored.ThumbnailFile);
                }
                if (items.All(existing => existing.Id != item.Id)) items.Add(item);
            }
            foreach (FoodMenuItem item in defaults)
                if (items.All(existing => existing.Id != item.Id) && items.All(existing => !String.Equals(existing.Name, item.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    items.Add(item);
                    SaveItem(item);
                }
        }

        private static void Save()
        {
            if (items.Count > 0) SaveItem(items[items.Count - 1]);
        }

        private static void SaveItem(FoodMenuItem item)
        {
            using (var connection = MySqlDatabase.OpenConnection())
            using (var command = new MySqlCommand("INSERT INTO menu_items (item_id, name, category, price, is_available, thumbnail_file, description) VALUES (@id, @name, @category, @price, @available, @thumbnail, @description) ON DUPLICATE KEY UPDATE name=VALUES(name), category=VALUES(category), price=VALUES(price), is_available=VALUES(is_available), thumbnail_file=VALUES(thumbnail_file), description=VALUES(description)", connection))
            {
                command.Parameters.AddWithValue("@id", item.Id);
                command.Parameters.AddWithValue("@name", item.Name);
                command.Parameters.AddWithValue("@category", item.Category);
                command.Parameters.AddWithValue("@price", item.Price);
                command.Parameters.AddWithValue("@available", item.IsAvailable);
                command.Parameters.AddWithValue("@thumbnail", item.ThumbnailFile ?? "");
                command.Parameters.AddWithValue("@description", item.Description ?? "");
                command.ExecuteNonQuery();
            }
        }
    }
}
