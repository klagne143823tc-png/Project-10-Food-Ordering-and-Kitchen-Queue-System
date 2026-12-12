using System;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    /// <summary>Small data model shared by the menu and its visual card.</summary>
    public sealed class FoodMenuItem
    {
        public event System.EventHandler Changed;
        public string Name { get; private set; }
        public string Id { get; private set; }
        public string Category { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public bool IsAvailable { get; private set; }
        public string ThumbnailFile { get; private set; }

        public FoodMenuItem(string name, string category, decimal price, bool isAvailable = true, string thumbnailFile = null, string description = null, string id = null)
        {
            Id = id ?? thumbnailFile ?? Guid.NewGuid().ToString("N");
            Name = name;
            Category = category;
            Description = description ?? String.Empty;
            Price = price;
            IsAvailable = isAvailable;
            ThumbnailFile = thumbnailFile;
        }

        public void SetName(string name)
        {
            if (String.IsNullOrWhiteSpace(name)) throw new ArgumentException("A menu item name is required.", "name");
            Name = name.Trim();
            Changed?.Invoke(this, System.EventArgs.Empty);
        }

        public void SetDescription(string description)
        {
            Description = description ?? String.Empty;
            Changed?.Invoke(this, System.EventArgs.Empty);
        }

        public void SetAvailability(bool isAvailable)
        {
            IsAvailable = isAvailable;
            Changed?.Invoke(this, System.EventArgs.Empty);
        }

        public void SetPrice(decimal price)
        {
            if (price < 0) throw new ArgumentOutOfRangeException("price");
            Price = price;
            Changed?.Invoke(this, System.EventArgs.Empty);
        }

        public void SetCategory(string category)
        {
            if (String.IsNullOrWhiteSpace(category)) throw new ArgumentException("A menu category is required.", "category");
            Category = category;
            Changed?.Invoke(this, System.EventArgs.Empty);
        }

        public void SetThumbnail(string thumbnailFile)
        {
            ThumbnailFile = thumbnailFile;
            Changed?.Invoke(this, System.EventArgs.Empty);
        }
    }
}
