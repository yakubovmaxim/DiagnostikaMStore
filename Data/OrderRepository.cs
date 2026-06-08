using System.Data.Common;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Data;

internal sealed class OrderRepository
{
    public static readonly string[] Statuses = OrderStatusUi.AvailableStatuses;

    public int CreateOrder(int userId, IReadOnlyCollection<CartItem> cartItems, OrderCheckout checkout)
    {
        if (cartItems.Count == 0)
        {
            throw new InvalidOperationException("Корзина пуста.");
        }

        using var connection = Database.CreateConnection();
        connection.Open();
        EnsureCheckoutColumns(connection);
        using var transaction = connection.BeginTransaction();

        try
        {
            using var orderCommand = connection.CreateCommand();
            orderCommand.Transaction = transaction;
            const string insertOrderSql = """
                INSERT INTO orders (
                    user_id, status, delivery_address, payment_method, items_price,
                    delivery_price, insurance_enabled, insurance_price, total_price
                )
                VALUES (
                    @userId, @status, @deliveryAddress, @paymentMethod, @itemsPrice,
                    @deliveryPrice, @insuranceEnabled, @insurancePrice, @totalPrice
                );
                """;
            orderCommand.AddParameter("@userId", userId);
            orderCommand.AddParameter("@status", Statuses[0]);
            orderCommand.AddParameter("@deliveryAddress", checkout.DeliveryAddress);
            orderCommand.AddParameter("@paymentMethod", checkout.PaymentMethod);
            orderCommand.AddParameter("@itemsPrice", checkout.ItemsPrice);
            orderCommand.AddParameter("@deliveryPrice", checkout.DeliveryPrice);
            orderCommand.AddParameter("@insuranceEnabled", checkout.InsuranceEnabled);
            orderCommand.AddParameter("@insurancePrice", checkout.InsurancePrice);
            orderCommand.AddParameter("@totalPrice", checkout.TotalPrice);

            var orderId = Database.ExecuteInsertAndGetId(orderCommand, insertOrderSql);

            foreach (var item in cartItems)
            {
                using var stockCommand = connection.CreateCommand();
                stockCommand.Transaction = transaction;
                stockCommand.CommandText = """
                    UPDATE products
                    SET quantity = quantity - @quantity
                    WHERE id = @productId AND quantity >= @quantity;
                    """;
                stockCommand.AddParameter("@quantity", item.Quantity);
                stockCommand.AddParameter("@productId", item.ProductId);

                if (stockCommand.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException($"Недостаточно товара на складе: {item.ProductName}");
                }

                using var itemCommand = connection.CreateCommand();
                itemCommand.Transaction = transaction;
                itemCommand.CommandText = """
                    INSERT INTO order_items (order_id, product_id, quantity, price)
                    VALUES (@orderId, @productId, @quantity, @price);
                    """;
                itemCommand.AddParameter("@orderId", orderId);
                itemCommand.AddParameter("@productId", item.ProductId);
                itemCommand.AddParameter("@quantity", item.Quantity);
                itemCommand.AddParameter("@price", item.Price);
                itemCommand.ExecuteNonQuery();
            }

            transaction.Commit();
            return orderId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public List<Order> GetOrdersByUser(int userId)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        EnsureCheckoutColumns(connection);

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT o.id, o.user_id, u.full_name AS user_name, o.status, o.delivery_address,
                   o.payment_method, o.items_price, o.delivery_price, o.insurance_enabled,
                   o.insurance_price, o.total_price, o.created_at
            FROM orders o
            INNER JOIN users u ON u.id = o.user_id
            WHERE o.user_id = @userId
            ORDER BY o.created_at DESC;
            """;
        command.AddParameter("@userId", userId);

        return ReadOrders(command);
    }

    public List<Order> GetAllOrders()
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        EnsureCheckoutColumns(connection);

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT o.id, o.user_id, u.full_name AS user_name, o.status, o.delivery_address,
                   o.payment_method, o.items_price, o.delivery_price, o.insurance_enabled,
                   o.insurance_price, o.total_price, o.created_at
            FROM orders o
            INNER JOIN users u ON u.id = o.user_id
            ORDER BY o.created_at DESC;
            """;

        return ReadOrders(command);
    }

    public List<OrderItem> GetOrderItems(int orderId)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT oi.id, oi.order_id, oi.product_id, p.name AS product_name, oi.quantity, oi.price
            FROM order_items oi
            INNER JOIN products p ON p.id = oi.product_id
            WHERE oi.order_id = @orderId
            ORDER BY oi.id;
            """;
        command.AddParameter("@orderId", orderId);

        using var reader = command.ExecuteReader();
        var items = new List<OrderItem>();
        while (reader.Read())
        {
            items.Add(new OrderItem
            {
                Id = DbReader.Int32(reader, "id"),
                OrderId = DbReader.Int32(reader, "order_id"),
                ProductId = DbReader.Int32(reader, "product_id"),
                ProductName = DbReader.String(reader, "product_name"),
                Quantity = DbReader.Int32(reader, "quantity"),
                Price = DbReader.Decimal(reader, "price")
            });
        }

        return items;
    }

    public void UpdateStatus(int orderId, string status)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE orders SET status = @status WHERE id = @id;";
        command.AddParameter("@status", status);
        command.AddParameter("@id", orderId);
        command.ExecuteNonQuery();
    }

    public List<Order> GetOrdersForRole(int roleId)
    {
        var statuses = roleId switch
        {
            RoleIds.Administrator => new[] { "Новый" },
            RoleIds.OrderManager => new[] { "Подтвержден", "Принят менеджером" },
            RoleIds.Picker => new[] { "Передан на сборку", "Сборка заказа" },
            RoleIds.Courier => new[] { "Собран", "В доставке" },
            _ => Array.Empty<string>()
        };

        if (statuses.Length == 0)
        {
            return [];
        }

        using var connection = Database.CreateConnection();
        connection.Open();
        EnsureCheckoutColumns(connection);

        using var command = connection.CreateCommand();
        var statusParameters = new List<string>();
        for (var index = 0; index < statuses.Length; index++)
        {
            var parameterName = $"@status{index}";
            statusParameters.Add(parameterName);
            command.AddParameter(parameterName, statuses[index]);
        }

        command.CommandText = $"""
            SELECT o.id, o.user_id, u.full_name AS user_name, o.status, o.delivery_address,
                   o.payment_method, o.items_price, o.delivery_price, o.insurance_enabled,
                   o.insurance_price, o.total_price, o.created_at
            FROM orders o
            INNER JOIN users u ON u.id = o.user_id
            WHERE o.status IN ({string.Join(", ", statusParameters)})
            ORDER BY o.created_at;
            """;

        return ReadOrders(command);
    }

    public string? GetNextStatus(int roleId, string currentStatus)
    {
        return (roleId, currentStatus) switch
        {
            (RoleIds.Administrator, "Новый") => "Подтвержден",
            (RoleIds.OrderManager, "Подтвержден") => "Принят менеджером",
            (RoleIds.OrderManager, "Принят менеджером") => "Передан на сборку",
            (RoleIds.Picker, "Передан на сборку") => "Сборка заказа",
            (RoleIds.Picker, "Сборка заказа") => "Собран",
            (RoleIds.Courier, "Собран") => "В доставке",
            (RoleIds.Courier, "В доставке") => "Доставлен",
            _ => null
        };
    }

    private static List<Order> ReadOrders(DbCommand command)
    {
        using var reader = command.ExecuteReader();
        var orders = new List<Order>();
        while (reader.Read())
        {
            orders.Add(new Order
            {
                Id = DbReader.Int32(reader, "id"),
                UserId = DbReader.Int32(reader, "user_id"),
                UserName = DbReader.String(reader, "user_name"),
                Status = DbReader.String(reader, "status"),
                DeliveryAddress = DbReader.String(reader, "delivery_address"),
                PaymentMethod = DbReader.String(reader, "payment_method"),
                ItemsPrice = DbReader.Decimal(reader, "items_price"),
                DeliveryPrice = DbReader.Decimal(reader, "delivery_price"),
                InsuranceEnabled = Convert.ToBoolean(reader["insurance_enabled"]),
                InsurancePrice = DbReader.Decimal(reader, "insurance_price"),
                TotalPrice = DbReader.Decimal(reader, "total_price"),
                CreatedAt = DbReader.DateTime(reader, "created_at")
            });
        }

        return orders;
    }

    private static void EnsureCheckoutColumns(DbConnection connection)
    {
        EnsureColumn(connection, "delivery_address", "NVARCHAR(500) NOT NULL DEFAULT N''");
        EnsureColumn(connection, "payment_method", "NVARCHAR(100) NOT NULL DEFAULT N'Наличными при получении'");
        EnsureColumn(connection, "items_price", "DECIMAL(12, 2) NOT NULL DEFAULT 0");
        EnsureColumn(connection, "delivery_price", "DECIMAL(12, 2) NOT NULL DEFAULT 0");
        EnsureColumn(connection, "insurance_enabled", "BIT NOT NULL DEFAULT 0");
        EnsureColumn(connection, "insurance_price", "DECIMAL(12, 2) NOT NULL DEFAULT 0");
    }

    private static void EnsureColumn(DbConnection connection, string name, string definition)
    {
        using var checkCommand = connection.CreateCommand();
        checkCommand.CommandText =
            "SELECT COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.orders') AND name = @columnName;";
        checkCommand.AddParameter("@columnName", name);
        if (Convert.ToInt32(checkCommand.ExecuteScalar()) > 0)
        {
            return;
        }

        using var alterCommand = connection.CreateCommand();
        alterCommand.CommandText = $"ALTER TABLE dbo.orders ADD {name} {definition};";
        alterCommand.ExecuteNonQuery();
    }
}
