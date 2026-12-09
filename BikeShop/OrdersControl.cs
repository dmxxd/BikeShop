using System.Data;
using System.Drawing;

namespace BikeShop;

public sealed class OrdersControl : UserControl
{
    private readonly User user;
    private readonly DataGridView grid = AppStyle.Grid();
    private readonly TextBox search = AppStyle.TextBox();
    private readonly Label count = AppStyle.Label(string.Empty, 9f);

    public OrdersControl(User user)
    {
        this.user = user;
        BackColor = AppStyle.White;
        Dock = DockStyle.Fill;
        Padding = new Padding(24, 20, 24, 16);

        Controls.Add(grid);
        Controls.Add(BuildToolbar());
        Controls.Add(BuildHeader());
        LoadOrders();
    }

    private Control BuildHeader()
    {
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 8)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        header.Controls.Add(AppStyle.Label("Заказы", 18f, true), 0, 0);
        header.Controls.Add(count, 0, 1);
        if (user.CanEditOrders)
        {
            var add = AppStyle.Button("Добавить заказ", true, 180);
            add.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            add.Margin = new Padding(8, 0, 0, 0);
            add.Click += (_, _) => EditOrder(null);
            header.Controls.Add(add, 1, 0);
            header.SetRowSpan(add, 2);
        }
        return header;
    }

    private Control BuildToolbar()
    {
        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, 4, 0, 8),
            Margin = new Padding(0)
        };
        search.PlaceholderText = "Поиск по номеру, клиенту, адресу или коду";
        search.Width = 400;
        search.Margin = new Padding(0, 4, 8, 4);
        search.TextChanged += (_, _) => LoadOrders();
        toolbar.Controls.Add(search);
        if (user.CanEditOrders)
        {
            var edit = AppStyle.Button("Изменить", false, 120);
            edit.Margin = new Padding(0, 4, 8, 4);
            edit.Click += (_, _) => EditSelected();
            toolbar.Controls.Add(edit);
            var delete = AppStyle.Button("Удалить", false, 110);
            delete.Margin = new Padding(0, 4, 0, 4);
            delete.Click += (_, _) => DeleteSelected();
            toolbar.Controls.Add(delete);
        }

        AppStyle.StyleGrid(grid);
        grid.CellDoubleClick += (_, _) => EditSelected();
        return toolbar;
    }

    private void LoadOrders()
    {
        try
        {
            var term = search.Text.Trim();
            var sql = @"
SELECT o.id AS id,
       ISNULL(CONVERT(nvarchar(10), o.order_date, 104), N'не указана') AS order_date,
       ISNULL(CONVERT(nvarchar(10), o.delivery_date, 104), N'не указана') AS delivery_date,
       u.full_name AS client, pp.address AS pickup, st.name AS status, o.code AS code,
       ISNULL(STUFF((SELECT ', ' + p.article + ' x' + CONVERT(varchar, oi.quantity)
                     FROM dbo.order_items oi JOIN dbo.products p ON p.id = oi.product_id
                     WHERE oi.order_id = o.id FOR XML PATH('')), 1, 2, ''), N'—') AS items,
       ISNULL((SELECT SUM(CAST(ROUND(p.price * (1 - p.discount / 100.0), 0) AS INT) * oi.quantity)
               FROM dbo.order_items oi JOIN dbo.products p ON p.id = oi.product_id
               WHERE oi.order_id = o.id), 0) AS total
FROM dbo.orders o
LEFT JOIN dbo.users u ON u.id = o.client_id
LEFT JOIN dbo.pickup_points pp ON pp.id = o.pickup_point_id
LEFT JOIN dbo.order_statuses st ON st.id = o.status_id";
            var parameters = new List<Microsoft.Data.SqlClient.SqlParameter>();
            if (term.Length > 0)
            {
                sql += " WHERE CAST(o.id AS nvarchar) LIKE @term OR u.full_name LIKE @term " +
                       "OR pp.address LIKE @term OR CAST(o.code AS nvarchar) LIKE @term";
                parameters.Add(Db.P("@term", $"%{term}%"));
            }
            sql += " ORDER BY o.id";

            var table = Db.Query(sql, parameters.ToArray());
            grid.DataSource = table;
            var names = new Dictionary<string, string>
            {
                ["id"] = "№", ["items"] = "Состав заказа", ["order_date"] = "Дата заказа",
                ["delivery_date"] = "Дата доставки", ["pickup"] = "Пункт выдачи",
                ["client"] = "Клиент", ["code"] = "Код", ["status"] = "Статус", ["total"] = "Сумма"
            };
            foreach (var pair in names)
                if (grid.Columns[pair.Key] is not null) grid.Columns[pair.Key]!.HeaderText = pair.Value;
            ApplyColumnWeights();
            count.Text = $"Всего заказов: {grid.Rows.Count}";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить заказы.\n\n" + ex.Message,
                "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Пропорции колонок задаются весами: в режиме Fill прямая установка
    /// Width приводит к исключению при отрисовке. Даты получают ширину по
    /// содержимому, иначе «20.04.2023» обрезается многоточием.
    /// </summary>
    private void ApplyColumnWeights()
    {
        foreach (var key in new[] { "order_date", "delivery_date" })
        {
            if (grid.Columns[key] is null) continue;
            grid.Columns[key]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            grid.Columns[key]!.MinimumWidth = 92;
        }

        var weights = new Dictionary<string, int>
        {
            ["id"] = 4, ["client"] = 16, ["pickup"] = 20, ["status"] = 8,
            ["code"] = 6, ["items"] = 20, ["total"] = 8
        };
        foreach (var pair in weights)
            if (grid.Columns[pair.Key] is not null) grid.Columns[pair.Key]!.FillWeight = pair.Value;
    }

    private void EditSelected()
    {
        if (!user.CanEditOrders || grid.CurrentRow is null) return;
        EditOrder(Convert.ToInt32(grid.CurrentRow.Cells["id"].Value));
    }

    private void DeleteSelected()
    {
        if (!user.CanEditOrders || grid.CurrentRow is null) return;
        var id = Convert.ToInt32(grid.CurrentRow.Cells["id"].Value);
        var confirm = MessageBox.Show($"Удалить заказ № {id}?", "Удаление заказа",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (confirm != DialogResult.Yes) return;
        try
        {
            Db.Execute("DELETE FROM dbo.orders WHERE id = @id", Db.P("@id", id));
            LoadOrders();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось удалить заказ.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void EditOrder(int? id)
    {
        using var form = new OrderEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK) LoadOrders();
    }
}
