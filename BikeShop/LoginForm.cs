using System.Drawing;

namespace BikeShop;

public sealed class LoginForm : Form
{
    private readonly TextBox login = AppStyle.TextBox();
    private readonly TextBox password = AppStyle.TextBox();
    private readonly Label error = AppStyle.Label(string.Empty, 9f);
    private readonly Button enterButton = AppStyle.Button("Войти", true, 320);

    public LoginForm()
    {
        Text = "ООО «ВелосипедДрайв» — вход в систему";
        Icon = LoadIcon();
        AppStyle.Prepare(this, new Size(1000, 620));
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Controls.Add(BuildLoginPanel());
        Controls.Add(BuildHeroPanel());
        AppStyle.Finish(this, new Size(900, 560));

        AcceptButton = enterButton;
        login.Focus();
    }

    /// <summary>Левая декоративная панель с логотипом компании.</summary>
    private Control BuildHeroPanel()
    {
        var hero = new TableLayoutPanel
        {
            Dock = DockStyle.Left,
            Width = 390,
            BackColor = AppStyle.Secondary,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(32, 40, 32, 32)
        };
        hero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 3; i++) hero.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        hero.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var card = new Panel
        {
            Size = new Size(280, 190),
            BackColor = AppStyle.Secondary,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 0, 28)
        };
        card.Controls.Add(new PictureBox
        {
            Image = LoadLogo(),
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom
        });

        var title = new Label
        {
            Text = "ООО «ВелосипедДрайв»",
            Font = AppStyle.Font(15f, FontStyle.Bold),
            ForeColor = AppStyle.White,
            AutoSize = true,
            MaximumSize = new Size(326, 0),
            Margin = new Padding(0, 0, 0, 8)
        };

        var subtitle = new Label
        {
            Text = "Информационная система магазина велосипедов",
            Font = AppStyle.Font(10f),
            ForeColor = ColorTranslator.FromHtml("#E6E1FA"),
            AutoSize = true,
            MaximumSize = new Size(326, 0),
            Margin = new Padding(0)
        };

        hero.Controls.Add(card, 0, 0);
        hero.Controls.Add(title, 0, 1);
        hero.Controls.Add(subtitle, 0, 2);
        return hero;
    }

    /// <summary>Правая панель: поля ввода и кнопки. Высоты строк считаются по шрифту.</summary>
    private Control BuildLoginPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = AppStyle.White,
            ColumnCount = 1,
            RowCount = 0,
            Padding = new Padding(60, 56, 60, 40)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(panel, AppStyle.Label("Вход в систему", 19f, true));
        AddRow(panel, new Label
        {
            Text = "Введите логин и пароль или продолжите как гость.",
            Font = AppStyle.Font(10f),
            ForeColor = AppStyle.Muted,
            AutoSize = true,
            MaximumSize = new Size(470, 0),
            Margin = new Padding(0, 4, 0, 16)
        });
        AddRow(panel, AppStyle.Label("Логин", 9f));
        AddRow(panel, login);
        AddRow(panel, AppStyle.Label("Пароль", 9f));
        password.UseSystemPasswordChar = true;
        AddRow(panel, password);

        error.MaximumSize = new Size(470, 0);
        error.Margin = new Padding(0, 8, 0, 4);
        AddRow(panel, error);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Margin = new Padding(0, 8, 0, 0)
        };
        enterButton.Click += (_, _) => TryLogin();
        var guest = AppStyle.Button("Продолжить как гость", false, 320);
        guest.Click += (_, _) => OpenMain(User.GuestUser);
        buttons.Controls.Add(enterButton);
        buttons.Controls.Add(guest);
        AddRow(panel, buttons);

        // Свободное место снизу: при увеличении окна контент остаётся сверху.
        panel.RowCount++;
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return panel;
    }

    private static void AddRow(TableLayoutPanel panel, Control control)
    {
        var row = panel.RowCount++;
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        control.Dock = DockStyle.Top;
        panel.Controls.Add(control, 0, row);
    }

    private void TryLogin()
    {
        error.Text = string.Empty;
        if (string.IsNullOrWhiteSpace(login.Text) || string.IsNullOrWhiteSpace(password.Text))
        {
            error.Text = "Заполните логин и пароль.";
            error.ForeColor = ColorTranslator.FromHtml("#C62828");
            return;
        }

        try
        {
            var table = Db.Query(
                "SELECT u.id, r.id AS role_id, r.name AS role, u.full_name, u.login " +
                "FROM dbo.users u JOIN dbo.roles r ON r.id = u.role_id " +
                "WHERE LOWER(u.login) = LOWER(@login) AND u.password = @password",
                Db.P("@login", login.Text.Trim()),
                Db.P("@password", password.Text));

            if (table.Rows.Count == 0)
            {
                error.Text = "Неверный логин или пароль.";
                error.ForeColor = ColorTranslator.FromHtml("#C62828");
                return;
            }

            var row = table.Rows[0];
            OpenMain(new User(
                Convert.ToInt32(row["id"]),
                row["role"].ToString() ?? string.Empty,
                row["full_name"].ToString() ?? string.Empty,
                row["login"].ToString() ?? string.Empty,
                Convert.ToInt32(row["role_id"])));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось проверить учётные данные.\n" +
                "Убедитесь, что запущен SQL Server и выполнен database.sql.\n\n" + ex.Message,
                "Ошибка базы данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void OpenMain(User user)
    {
        var main = new MainForm(user);
        main.FormClosed += (_, _) => Show();
        Hide();
        main.Show();
    }

    internal static Icon? LoadIcon()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Resources", "icon.ico");
        return File.Exists(path) ? new Icon(path) : null;
    }

    internal static Image? LoadLogo()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Resources", "logo.png");
        return File.Exists(path) ? Image.FromFile(path) : null;
    }
}
