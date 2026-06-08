namespace DiagnostikaMStore.Models;

internal sealed class CurrentUser
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public bool IsAdministrator => RoleId == RoleIds.Administrator;
    public bool IsCustomer => RoleId == RoleIds.User;
    public bool IsOrderManager => RoleId == RoleIds.OrderManager;
    public bool IsPicker => RoleId == RoleIds.Picker;
    public bool IsCourier => RoleId == RoleIds.Courier;

    public string RoleName => RoleId switch
    {
        RoleIds.Administrator => "Администратор",
        RoleIds.User => "Пользователь",
        RoleIds.OrderManager => "Менеджер заказов",
        RoleIds.Picker => "Сборщик",
        RoleIds.Courier => "Курьер",
        _ => "Сотрудник"
    };
}
