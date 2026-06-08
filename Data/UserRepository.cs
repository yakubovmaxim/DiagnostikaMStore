using DiagnostikaMStore.Models;

namespace DiagnostikaMStore.Data;

internal sealed class UserRepository
{
    public void UpdateProfile(CurrentUser user, string fullName, string email, string login, string phone)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var duplicateCommand = connection.CreateCommand();
        duplicateCommand.CommandText = """
            SELECT COUNT(*)
            FROM users
            WHERE id <> @id AND (login = @login OR email = @email);
            """;
        duplicateCommand.AddParameter("@id", user.Id);
        duplicateCommand.AddParameter("@login", login);
        duplicateCommand.AddParameter("@email", email);

        if (Convert.ToInt32(duplicateCommand.ExecuteScalar()) > 0)
        {
            throw new InvalidOperationException("Пользователь с таким логином или email уже существует.");
        }

        using var updateCommand = connection.CreateCommand();
        updateCommand.CommandText = """
            UPDATE users
            SET full_name = @fullName,
                email = @email,
                login = @login,
                phone = @phone
            WHERE id = @id;
            """;
        updateCommand.AddParameter("@fullName", fullName);
        updateCommand.AddParameter("@email", email);
        updateCommand.AddParameter("@login", login);
        updateCommand.AddParameter("@phone", phone);
        updateCommand.AddParameter("@id", user.Id);
        updateCommand.ExecuteNonQuery();

        user.FullName = fullName;
        user.Email = email;
        user.Login = login;
        user.Phone = phone;
    }

    public List<UserListItem> GetAll()
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT u.id, u.role_id, r.name AS role_name, u.full_name, u.email, u.login, u.phone, u.created_at
            FROM users u
            INNER JOIN roles r ON r.id = u.role_id
            ORDER BY u.created_at DESC;
            """;

        using var reader = command.ExecuteReader();
        var users = new List<UserListItem>();
        while (reader.Read())
        {
            users.Add(new UserListItem
            {
                Id = DbReader.Int32(reader, "id"),
                RoleId = DbReader.Int32(reader, "role_id"),
                RoleName = DbReader.String(reader, "role_name"),
                FullName = DbReader.String(reader, "full_name"),
                Email = DbReader.String(reader, "email"),
                Login = DbReader.String(reader, "login"),
                Phone = DbReader.String(reader, "phone"),
                CreatedAt = DbReader.DateTime(reader, "created_at")
            });
        }

        return users;
    }

    public List<RoleListItem> GetRoles()
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, name FROM roles ORDER BY id;";

        using var reader = command.ExecuteReader();
        var roles = new List<RoleListItem>();
        while (reader.Read())
        {
            roles.Add(new RoleListItem
            {
                Id = DbReader.Int32(reader, "id"),
                Name = DbReader.String(reader, "name")
            });
        }

        return roles;
    }

    public void UpdateUser(UserListItem user, int roleId, string fullName, string email, string login, string phone)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var duplicateCommand = connection.CreateCommand();
        duplicateCommand.CommandText = """
            SELECT COUNT(*)
            FROM users
            WHERE id <> @id AND (login = @login OR email = @email);
            """;
        duplicateCommand.AddParameter("@id", user.Id);
        duplicateCommand.AddParameter("@login", login);
        duplicateCommand.AddParameter("@email", email);

        if (Convert.ToInt32(duplicateCommand.ExecuteScalar()) > 0)
        {
            throw new InvalidOperationException("Пользователь с таким логином или email уже существует.");
        }

        using var updateCommand = connection.CreateCommand();
        updateCommand.CommandText = """
            UPDATE users
            SET role_id = @roleId,
                full_name = @fullName,
                email = @email,
                login = @login,
                phone = @phone
            WHERE id = @id;
            """;
        updateCommand.AddParameter("@roleId", roleId);
        updateCommand.AddParameter("@fullName", fullName);
        updateCommand.AddParameter("@email", email);
        updateCommand.AddParameter("@login", login);
        updateCommand.AddParameter("@phone", phone);
        updateCommand.AddParameter("@id", user.Id);
        updateCommand.ExecuteNonQuery();
    }
}
