namespace BikeShop;

/// <summary>
/// Пользователь системы. Права определяются идентификатором роли (1 — администратор,
/// 2 — менеджер, 3 — авторизированный клиент): сравнение только по названию роли
/// ломалось бы при любом расхождении в написании, например из-за кодировки.
/// </summary>
public sealed record User(int Id, string Role, string FullName, string Login, int RoleId = 0)
{
    public const string Admin = "Администратор";
    public const string Manager = "Менеджер";
    public const string Client = "Авторизированный клиент";
    public const string Guest = "Гость";

    private bool IsAdmin => RoleId == 1 || Role == Admin;
    private bool IsManager => RoleId == 2 || Role == Manager;

    public bool CanSearch => IsAdmin || IsManager;
    public bool CanViewOrders => IsAdmin || IsManager;
    public bool CanEditProducts => IsAdmin;
    public bool CanEditOrders => IsAdmin;
    public bool IsGuest => Role == Guest;

    public static User GuestUser => new(0, Guest, "Гость", string.Empty);
}
