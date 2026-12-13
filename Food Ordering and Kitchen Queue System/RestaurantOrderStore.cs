using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MySqlConnector;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public sealed class RestaurantOrderLine
    {
        public string Name { get; private set; }
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }
        public decimal LineTotal { get { return UnitPrice * Quantity; } }

        internal RestaurantOrderLine(string name, decimal unitPrice, int quantity)
        {
            Name = name;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }

    public sealed class RestaurantOrder
    {
        public int Number { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public string OrderType { get; private set; }
        public string Destination { get; private set; }
        public string CustomerName { get; private set; }
        public string StartedBy { get; private set; }
        public string SpecialInstructions { get; private set; }
        public string Status { get; internal set; }
        public string PaymentMethod { get; internal set; }
        public string PaymentChannel { get; internal set; }
        public string PaidBy { get; internal set; }
        public DateTime? PaidAt { get; internal set; }
        public bool IsPaid { get { return PaidAt.HasValue; } }
        public IList<RestaurantOrderLine> Items { get; private set; }
        public decimal Subtotal { get { return Items.Sum(item => item.LineTotal); } }
        public decimal DiscountRate { get; private set; }
        public decimal Discount { get { return Math.Round(Subtotal * DiscountRate, 2, MidpointRounding.AwayFromZero); } }
        public decimal Vat { get { return Math.Round((Subtotal - Discount) * 0.05m, 2, MidpointRounding.AwayFromZero); } }
        public decimal Total { get { return Subtotal - Discount + Vat; } }

        internal RestaurantOrder(int number, DateTime createdAt, string orderType, string destination, string customerName, string startedBy, string instructions, string status, IEnumerable<RestaurantOrderLine> items, decimal discountRate)
        {
            Number = number;
            CreatedAt = createdAt;
            OrderType = orderType ?? "Dine-in";
            Destination = destination ?? "";
            CustomerName = customerName ?? "";
            StartedBy = startedBy ?? "Staff";
            SpecialInstructions = instructions ?? "";
            Status = status ?? "Draft";
            Items = (items ?? Enumerable.Empty<RestaurantOrderLine>()).ToList().AsReadOnly();
            DiscountRate = Math.Max(0m, Math.Min(1m, discountRate));
        }
    }

    /// <summary>Shared local order ledger used by the cashier, kitchen, ready-orders and reports screens.</summary>
    public static class RestaurantOrderStore
    {
        public const decimal CustomerDiscountRate = 0.10m;
        private static readonly object Sync = new object();
        public static IList<RestaurantOrder> GetAll()
        {
            lock (Sync) return Load().OrderByDescending(order => order.CreatedAt).ToList().AsReadOnly();
        }

        public static RestaurantOrder Get(int number)
        {
            lock (Sync) return Load().FirstOrDefault(order => order.Number == number);
        }

        public static RestaurantOrder Create(string orderType, string destination, string customerName, string startedBy, string instructions, IEnumerable<RestaurantOrderLine> lines)
        {
            lock (Sync)
            {
                var lineList = (lines ?? Enumerable.Empty<RestaurantOrderLine>()).Where(line => line != null && line.Quantity > 0).ToList();
                if (lineList.Count == 0) throw new InvalidOperationException("Add at least one menu item before saving this order.");
                List<RestaurantOrder> current = Load();
                int number = current.Count == 0 ? 1001 : current.Max(order => order.Number) + 1;
                var createdOrder = new RestaurantOrder(number, DateTime.Now, orderType, destination, customerName, startedBy, instructions, "Draft", lineList, CustomerDiscountRate);
                Insert(createdOrder);
                return createdOrder;
            }
        }

        public static void SendToKitchen(int number)
        {
            Update(number, order =>
            {
                if (order.Status == "Draft") order.Status = "New";
            });
        }

        public static void AdvanceKitchen(int number)
        {
            Update(number, order =>
            {
                if (order.Status == "New") order.Status = "Accepted";
                else if (order.Status == "Accepted") order.Status = "Preparing";
                else if (order.Status == "Preparing") order.Status = "Ready";
            });
        }

        public static void MarkServed(int number)
        {
            Update(number, order => { if (order.Status == "Ready") order.Status = "Served"; });
        }

        public static void Cancel(int number)
        {
            Update(number, order => { if (order.Status != "Served") order.Status = "Cancelled"; });
        }

        public static void RecordPayment(int number, string channel, string method, decimal amountReceived, string cashier)
        {
            Update(number, order =>
            {
                if (order.IsPaid) throw new InvalidOperationException("A payment has already been recorded for this order.");
                if (amountReceived < order.Total) throw new InvalidOperationException("The payment amount is less than the order total.");
                order.PaymentChannel = channel ?? "Walk-in";
                order.PaymentMethod = method ?? "Cash";
                order.PaidBy = cashier ?? "Cashier";
                order.PaidAt = DateTime.Now;
            });
        }

        private static void Update(int number, Action<RestaurantOrder> action)
        {
            lock (Sync)
            {
                List<RestaurantOrder> current = Load();
                RestaurantOrder order = current.FirstOrDefault(candidate => candidate.Number == number);
                if (order == null) throw new InvalidOperationException("Order #" + number + " was not found.");
                action(order);
                PersistOrder(order);
            }
        }

        private static List<RestaurantOrder> Load()
        {
            var rows = new List<OrderRow>();
            var lines = new Dictionary<int, List<RestaurantOrderLine>>();
            using (var connection = MySqlDatabase.OpenConnection())
            {
                using (var command = new MySqlCommand("SELECT order_number, created_at, order_type, destination, customer_name, started_by, special_instructions, status, discount_rate, payment_channel, payment_method, paid_by, paid_at FROM orders ORDER BY created_at", connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var row = new OrderRow
                        {
                            Number = reader.GetInt32(reader.GetOrdinal("order_number")),
                            CreatedAt = DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("created_at")), DateTimeKind.Local),
                            OrderType = reader.GetString(reader.GetOrdinal("order_type")), Destination = reader.GetString(reader.GetOrdinal("destination")),
                            CustomerName = reader.GetString(reader.GetOrdinal("customer_name")), StartedBy = reader.GetString(reader.GetOrdinal("started_by")),
                            Instructions = reader.IsDBNull(reader.GetOrdinal("special_instructions")) ? "" : reader.GetString(reader.GetOrdinal("special_instructions")),
                            Status = reader.GetString(reader.GetOrdinal("status")), DiscountRate = reader.GetDecimal(reader.GetOrdinal("discount_rate")),
                            PaymentChannel = reader.IsDBNull(reader.GetOrdinal("payment_channel")) ? null : reader.GetString(reader.GetOrdinal("payment_channel")),
                            PaymentMethod = reader.IsDBNull(reader.GetOrdinal("payment_method")) ? null : reader.GetString(reader.GetOrdinal("payment_method")),
                            PaidBy = reader.IsDBNull(reader.GetOrdinal("paid_by")) ? null : reader.GetString(reader.GetOrdinal("paid_by")),
                            PaidAt = reader.IsDBNull(reader.GetOrdinal("paid_at")) ? (DateTime?)null : DateTime.SpecifyKind(reader.GetDateTime(reader.GetOrdinal("paid_at")), DateTimeKind.Local)
                        };
                        rows.Add(row);
                        lines[row.Number] = new List<RestaurantOrderLine>();
                    }
                }
                using (var command = new MySqlCommand("SELECT order_number, item_name, unit_price, quantity FROM order_lines ORDER BY order_number, line_number", connection))
                using (var reader = command.ExecuteReader())
                    while (reader.Read())
                    {
                        int number = reader.GetInt32(reader.GetOrdinal("order_number"));
                        if (lines.TryGetValue(number, out List<RestaurantOrderLine> orderLines))
                            orderLines.Add(new RestaurantOrderLine(reader.GetString(reader.GetOrdinal("item_name")), reader.GetDecimal(reader.GetOrdinal("unit_price")), reader.GetInt32(reader.GetOrdinal("quantity"))));
                    }
            }
            return rows.Select(row =>
            {
                var order = new RestaurantOrder(row.Number, row.CreatedAt, row.OrderType, row.Destination, row.CustomerName, row.StartedBy, row.Instructions, row.Status, lines[row.Number], row.DiscountRate)
                {
                    PaymentChannel = row.PaymentChannel,
                    PaymentMethod = row.PaymentMethod,
                    PaidBy = row.PaidBy,
                    PaidAt = row.PaidAt
                };
                return order;
            }).ToList();
        }

        private sealed class OrderRow
        {
            public int Number;
            public DateTime CreatedAt;
            public string OrderType, Destination, CustomerName, StartedBy, Instructions, Status, PaymentChannel, PaymentMethod, PaidBy;
            public decimal DiscountRate;
            public DateTime? PaidAt;
        }

        private static void Insert(RestaurantOrder order)
        {
            using (var connection = MySqlDatabase.OpenConnection())
            using (var transaction = connection.BeginTransaction())
            {
                using (var command = new MySqlCommand("INSERT INTO orders (order_number, created_at, order_type, destination, customer_name, started_by, special_instructions, status, discount_rate) VALUES (@number, @created, @type, @destination, @customer, @started, @instructions, @status, @discount)", connection, transaction))
                {
                    AddOrderParameters(command, order);
                    command.ExecuteNonQuery();
                }
                int lineNumber = 0;
                foreach (RestaurantOrderLine line in order.Items)
                using (var command = new MySqlCommand("INSERT INTO order_lines (order_number, line_number, item_name, unit_price, quantity) VALUES (@number, @line, @name, @price, @quantity)", connection, transaction))
                {
                    command.Parameters.AddWithValue("@number", order.Number);
                    command.Parameters.AddWithValue("@line", lineNumber++);
                    command.Parameters.AddWithValue("@name", line.Name);
                    command.Parameters.AddWithValue("@price", line.UnitPrice);
                    command.Parameters.AddWithValue("@quantity", line.Quantity);
                    command.ExecuteNonQuery();
                }
                transaction.Commit();
            }
        }

        private static void PersistOrder(RestaurantOrder order)
        {
            using (var connection = MySqlDatabase.OpenConnection())
            using (var command = new MySqlCommand("UPDATE orders SET status=@status, payment_channel=@channel, payment_method=@method, paid_by=@paid_by, paid_at=@paid_at WHERE order_number=@number", connection))
            {
                command.Parameters.AddWithValue("@status", order.Status);
                command.Parameters.AddWithValue("@channel", (object)order.PaymentChannel ?? DBNull.Value);
                command.Parameters.AddWithValue("@method", (object)order.PaymentMethod ?? DBNull.Value);
                command.Parameters.AddWithValue("@paid_by", (object)order.PaidBy ?? DBNull.Value);
                command.Parameters.AddWithValue("@paid_at", order.PaidAt.HasValue ? (object)order.PaidAt.Value : DBNull.Value);
                command.Parameters.AddWithValue("@number", order.Number);
                command.ExecuteNonQuery();
            }
        }

        private static void AddOrderParameters(MySqlCommand command, RestaurantOrder order)
        {
            command.Parameters.AddWithValue("@number", order.Number);
            command.Parameters.AddWithValue("@created", order.CreatedAt);
            command.Parameters.AddWithValue("@type", order.OrderType);
            command.Parameters.AddWithValue("@destination", order.Destination);
            command.Parameters.AddWithValue("@customer", order.CustomerName);
            command.Parameters.AddWithValue("@started", order.StartedBy);
            command.Parameters.AddWithValue("@instructions", order.SpecialInstructions);
            command.Parameters.AddWithValue("@status", order.Status);
            command.Parameters.AddWithValue("@discount", order.DiscountRate);
        }
    }
}

