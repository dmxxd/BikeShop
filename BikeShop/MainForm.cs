using System.Drawing;

namespace BikeShop;

public sealed class MainForm : Form
{
    private readonly User user;
    private readonly Button productsButton = new();
    private readonly Button ordersButton = new();
    private readonly Panel host = new();
    private Control? content;

    public MainForm(User user)
    {
        this.user = user;
        Text = "ООО «ВелосипедДрайв» — информационная система";
        Icon = LoginForm.LoadIcon();
        AppStyle.Prepare(this, new Size(1240, 700));

        Controls.Add(BuildWorkspace());
        Controls.Add(BuildSidebar());
        AppStyle.Finish(this, new Size(1000, 620));
        ShowProducts();
    }

    /// <summary>
    /// Боковое меню: логотип и навигация сверху, данные пользователя и выход
    /// прижаты к нижнему краю, поэтому не зависят от высоты окна и DPI.
    /// </summary>
    private Control BuildSidebar()
    {
        var sidebar = new TableLayoutPanel
        {
            Dock = DockStyle.Left,
            Width = 250,
            BackColor = AppStyle.Secondary,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(16, 16, 16, 16)
        };
        sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0)
        };

        var logoCard = new Panel
        {
            Size = new Size(218, 150),
            BackColor = AppStyle.Secondary,
            Padding = new Padding(8),
            Margin = new Padding(0, 0, 0, 12)
        };
        logoCard.Controls.Add(new PictureBox
        {
            Image = LoginForm.LoadLogo(),
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom
        });
        top.Controls.Add(logoCard);
        top.Controls.Add(new Label
        {
            Text = "Информационная система\nмагазина велосипедов",
            ForeColor = ColorTranslator.FromHtml("#E6E1FA"),
            Font = AppStyle.Font(9f),
            AutoSize = true,
            MaximumSize = new Size(218, 0),
            Margin = new Padding(0, 0, 0, 16)
        });

        productsButton.Text = "Каталог товаров";
        ordersButton.Text = "Заказы";
        SetupNav(productsButton);
        SetupNav(ordersButton);
        ordersButton.Visible = user.CanViewOrders;
        productsButton.Click += (_, _) => ShowProducts();
        ordersButton.Click += (_, _) => ShowOrders();

        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0)
        };
        nav.Controls.Add(productsButton);
        nav.Controls.Add(ordersButton);

        var bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0)
        };
        bottom.Controls.Add(new Label
        {
            Text = user.IsGuest ? "Гость" : user.FullName,
            ForeColor = AppStyle.White,
            Font = AppStyle.Font(10f, FontStyle.Bold),
            AutoSize = true,
            MaximumSize = new Size(218, 0),
            Margin = new Padding(0, 0, 0, 4)
        });
        bottom.Controls.Add(new Label
        {
            Text = user.IsGuest ? "Просмотр без авторизации" : user.Role,
            ForeColor = ColorTranslator.FromHtml("#DCD6F7"),
            Font = AppStyle.Font(9f),
            AutoSize = true,
            MaximumSize = new Size(218, 0),
            Margin = new Padding(0, 0, 0, 12)
        });
        var logout = new Button
        {
            Text = user.IsGuest ? "Вернуться к входу" : "Выйти из системы",
            Font = AppStyle.Font(9f),
            FlatStyle = FlatStyle.Flat,
            ForeColor = AppStyle.White,
            BackColor = Color.Transparent,
            Size = new Size(218, 40),
            Cursor = Cursors.Hand,
            Margin = new Padding(0)
        };
        logout.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#B9AEE8");
        logout.Click += (_, _) => Close();
        bottom.Controls.Add(logout);

        sidebar.Controls.Add(top, 0, 0);
        sidebar.Controls.Add(nav, 0, 1);
        sidebar.Controls.Add(new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) }, 0, 2);
        sidebar.Controls.Add(bottom, 0, 3);
        return sidebar;
    }

    private Control BuildWorkspace()
    {
        host.Dock = DockStyle.Fill;
        host.BackColor = AppStyle.White;
        host.Margin = new Padding(0);
        return host;
    }

    private void SetupNav(Button button)
    {
        button.Size = new Size(218, 46);
        button.MinimumSize = new Size(218, 46);
        button.AutoSize = false;
        button.FlatStyle = FlatStyle.Flat;
        button.Font = AppStyle.Font(10f, FontStyle.Bold);
        button.ForeColor = AppStyle.White;
        button.BackColor = button == productsButton ? AppStyle.Accent : Color.Transparent;
        button.FlatAppearance.BorderSize = 0;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(14, 0, 0, 0);
        button.Cursor = Cursors.Hand;
        button.Margin = new Padding(0, 0, 0, 6);
    }

    private void ShowProducts()
    {
        productsButton.BackColor = AppStyle.Accent;
        ordersButton.BackColor = Color.Transparent;
        ReplaceContent(new ProductsControl(user));
    }

    private void ShowOrders()
    {
        productsButton.BackColor = Color.Transparent;
        ordersButton.BackColor = AppStyle.Accent;
        ReplaceContent(new OrdersControl(user));
    }

    private void ReplaceContent(Control control)
    {
        if (content is not null)
        {
            host.Controls.Remove(content);
            content.Dispose();
        }
        content = control;
        control.Dock = DockStyle.Fill;
        host.Controls.Add(control);
        AppStyle.ScaleTree(control);
    }
}
