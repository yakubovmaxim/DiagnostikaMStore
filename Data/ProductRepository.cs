using System.Data.Common;
using DiagnostikaMStore.Models;

namespace DiagnostikaMStore.Data;

internal sealed class ProductRepository
{
    public List<Category> GetCategories()
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, name, description FROM categories ORDER BY name;";

        using var reader = command.ExecuteReader();
        var categories = new List<Category>();
        while (reader.Read())
        {
            categories.Add(new Category
            {
                Id = DbReader.Int32(reader, "id"),
                Name = DbReader.String(reader, "name"),
                Description = DbReader.String(reader, "description")
            });
        }

        return categories;
    }

    public List<Product> GetProducts(string search = "", int? categoryId = null)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        var where = new List<string>();

        if (!string.IsNullOrWhiteSpace(search))
        {
            where.Add("(p.name LIKE @search OR p.description LIKE @search OR p.characteristics LIKE @search)");
            command.AddParameter("@search", $"%{search.Trim()}%");
        }

        if (categoryId is > 0)
        {
            where.Add("p.category_id = @categoryId");
            command.AddParameter("@categoryId", categoryId.Value);
        }

        var whereSql = where.Count == 0 ? string.Empty : "WHERE " + string.Join(" AND ", where);
        command.CommandText = $"""
            SELECT p.id, p.category_id, c.name AS category_name, p.name, p.description,
                   p.characteristics, p.price, p.quantity, p.image, p.created_at
            FROM products p
            INNER JOIN categories c ON c.id = p.category_id
            {whereSql}
            ORDER BY p.name;
            """;

        using var reader = command.ExecuteReader();
        var products = new List<Product>();
        while (reader.Read())
        {
            products.Add(MapProduct(reader));
        }

        return products;
    }

    public Product? GetById(int id)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT p.id, p.category_id, c.name AS category_name, p.name, p.description,
                   p.characteristics, p.price, p.quantity, p.image, p.created_at
            FROM products p
            INNER JOIN categories c ON c.id = p.category_id
            WHERE p.id = @id;
            """;
        command.AddParameter("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapProduct(reader) : null;
    }

    public void Add(Product product)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        FillProductCommand(command, product);
        command.CommandText = """
            INSERT INTO products (category_id, name, description, characteristics, price, quantity, image)
            VALUES (@categoryId, @name, @description, @characteristics, @price, @quantity, @image);
            """;
        command.ExecuteNonQuery();
    }

    public void Update(Product product)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        FillProductCommand(command, product);
        command.AddParameter("@id", product.Id);
        command.CommandText = """
            UPDATE products
            SET category_id = @categoryId,
                name = @name,
                description = @description,
                characteristics = @characteristics,
                price = @price,
                quantity = @quantity,
                image = @image
            WHERE id = @id;
            """;
        command.ExecuteNonQuery();
    }

    public void Delete(int productId)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM products WHERE id = @id;";
        command.AddParameter("@id", productId);
        command.ExecuteNonQuery();
    }

    private static void FillProductCommand(DbCommand command, Product product)
    {
        command.AddParameter("@categoryId", product.CategoryId);
        command.AddParameter("@name", product.Name);
        command.AddParameter("@description", product.Description);
        command.AddParameter("@characteristics", product.Characteristics);
        command.AddParameter("@price", product.Price);
        command.AddParameter("@quantity", product.Quantity);
        command.AddParameter("@image", product.Image);
    }

    private static Product MapProduct(DbDataReader reader) => new()
    {
        Id = DbReader.Int32(reader, "id"),
        CategoryId = DbReader.Int32(reader, "category_id"),
        CategoryName = DbReader.String(reader, "category_name"),
        Name = DbReader.String(reader, "name"),
        Description = DbReader.String(reader, "description"),
        Characteristics = DbReader.String(reader, "characteristics"),
        Price = DbReader.Decimal(reader, "price"),
        Quantity = DbReader.Int32(reader, "quantity"),
        Image = DbReader.String(reader, "image"),
        CreatedAt = DbReader.DateTime(reader, "created_at")
    };
}
