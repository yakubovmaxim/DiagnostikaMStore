using DiagnostikaMStore.Models;

namespace DiagnostikaMStore.Data;

internal sealed class AuthRepository
{
    public CurrentUser? Login(string login, string password)
    {
        EnsureDefaultAccounts();

        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, role_id, full_name, email, login, password_hash, phone
            FROM users
            WHERE login = @login;
            """;
        command.AddParameter("@login", login);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        var passwordHash = DbReader.String(reader, "password_hash");
        if (!BCrypt.Net.BCrypt.Verify(password, passwordHash))
        {
            return null;
        }

        return ReadUser(reader);
    }

    public CurrentUser? GetByLogin(string login)
    {
        EnsureDefaultAccounts();

        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, role_id, full_name, email, login, phone
            FROM users
            WHERE login = @login;
            """;
        command.AddParameter("@login", login);

        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadUser(reader) : null;
    }

    public void Register(RegisterRequest request)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO users (role_id, full_name, email, login, password_hash, phone)
            VALUES (@roleId, @fullName, @email, @login, @passwordHash, @phone);
            """;
        command.AddParameter("@roleId", RoleIds.User);
        command.AddParameter("@fullName", request.FullName);
        command.AddParameter("@email", request.Email);
        command.AddParameter("@login", request.Login);
        command.AddParameter("@passwordHash", BCrypt.Net.BCrypt.HashPassword(request.Password));
        command.AddParameter("@phone", request.Phone);
        command.ExecuteNonQuery();
    }

    public bool LoginOrEmailExists(string login, string email)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*)
            FROM users
            WHERE login = @login OR email = @email;
            """;
        command.AddParameter("@login", login);
        command.AddParameter("@email", email);

        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static void EnsureDefaultAccounts()
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        EnsureAccount(connection, RoleIds.Administrator, "Администратор системы", "admin@diagnostika-m.local", "admin", "admin12345", "+7 (000) 000-00-00");
        EnsureAccount(connection, RoleIds.OrderManager, "Менеджер заказов", "manager@diagnostika-m.local", "manager", "Manager123", "+7 (000) 000-00-01");
        EnsureAccount(connection, RoleIds.Picker, "Сборщик заказов", "picker@diagnostika-m.local", "picker", "Picker123", "+7 (000) 000-00-02");
        EnsureAccount(connection, RoleIds.Courier, "Курьер службы доставки", "courier@diagnostika-m.local", "courier", "Courier123", "+7 (000) 000-00-03");
    }

    private static void EnsureAccount(
        System.Data.Common.DbConnection connection,
        int roleId,
        string fullName,
        string email,
        string login,
        string password,
        string phone)
    {
        using var countCommand = connection.CreateCommand();
        countCommand.CommandText = "SELECT COUNT(*) FROM users WHERE login = @login;";
        countCommand.AddParameter("@login", login);

        if (Convert.ToInt32(countCommand.ExecuteScalar()) > 0)
        {
            return;
        }

        using var insertCommand = connection.CreateCommand();
        insertCommand.CommandText = """
            INSERT INTO users (role_id, full_name, email, login, password_hash, phone)
            VALUES (@roleId, @fullName, @email, @login, @passwordHash, @phone);
            """;
        insertCommand.AddParameter("@roleId", roleId);
        insertCommand.AddParameter("@fullName", fullName);
        insertCommand.AddParameter("@email", email);
        insertCommand.AddParameter("@login", login);
        insertCommand.AddParameter("@passwordHash", BCrypt.Net.BCrypt.HashPassword(password));
        insertCommand.AddParameter("@phone", phone);
        insertCommand.ExecuteNonQuery();
    }

    private static CurrentUser ReadUser(System.Data.Common.DbDataReader reader)
    {
        return new CurrentUser
        {
            Id = DbReader.Int32(reader, "id"),
            RoleId = DbReader.Int32(reader, "role_id"),
            FullName = DbReader.String(reader, "full_name"),
            Email = DbReader.String(reader, "email"),
            Login = DbReader.String(reader, "login"),
            Phone = DbReader.String(reader, "phone")
        };
    }
}
