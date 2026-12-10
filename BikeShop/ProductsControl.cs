using System.Data;
using System.Drawing;

namespace BikeShop;

public sealed class ProductsControl : UserControl
{
    private readonly User user;
    private readonly DataGridView grid = AppStyle.Grid();
    private readonly TextBox search = AppStyle.TextBox();
    private readonly ComboBox category = AppStyle.ComboBox();
    private readonly ComboBox sort = AppStyle.ComboBox();
    private readonly Label count = AppStyle.Label(string.Empty, 9f);

    public ProductsControl(User user)
    {
        this.user = user;
        BackColor = AppStyle.White;
        Dock = DockStyle.Fill;
        Padding = new Padding(24, 20, 24, 16);

        Controls.Add(grid);
        Controls.Add(BuildToolbar());
        Controls.Add(BuildHeader());

        if (user.CanSearch) LoadCategories();
        LoadProducts();
    }

    // Заголовок раздела.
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

        header.Controls.Add(AppStyle.Label("Каталог товаров", 18f, true), 0, 0);
        header.Controls.Add(count, 0, 1);
        if (user.CanEditProducts)
        {
            var actions = new FlowLayoutPanel
            {
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Margin = new Padding(8, 0, 0, 0)
            };

            var add = AppStyle.Button("Добавить товар", true, 170);
            add.Click += (_, _) => EditProduct(null);
            var remove = AppStyle.Button("Удалить товар", false, 160);
            remove.Click += (_, _) => DeleteSelected();

            actions.Controls.Add(add);
            actions.Controls.Add(remove);
            header.Controls.Add(actions, 1, 0);
            header.SetRowSpan(actions, 2);
        }
        return header;
    }

    // Панель фильтров с переносом по строкам, чтобы элементы не пропадали.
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

        if (user.CanSearch)
        {
            search.PlaceholderText = "Поиск по названию, артикулу, описанию...";
            search.Width = 320;
            search.Margin = new Padding(0, 4, 8, 4);
            search.TextChanged += (_, _) => LoadProducts();
            toolbar.Controls.Add(search);

            category.Width = 190;
            category.Margin = new Padding(0, 4, 8, 4);
            category.SelectedIndexChanged += (_, _) => LoadProducts();
            toolbar.Controls.Add(category);

            sort.Items.AddRange(new object[]
            {
                "Без сортировки", "Цена: по возрастанию", "Цена: по убыванию",
                "Количество: по возрастанию", "Количество: по убыванию",
                "Скидка: по убыванию", "Наименование: А-Я"
            });
            sort.SelectedIndex = 0;
            sort.Width = 200;
            sort.Margin = new Padding(0, 4, 8, 4);
            sort.SelectedIndexChanged += (_, _) => LoadProducts();
            toolbar.Controls.Add(sort);

            var reset = AppStyle.Button("Сбросить", false, 110);
            reset.Margin = new Padding(0, 4, 0, 4);
            reset.Click += (_, _) =>
            {
                search.Text = string.Empty;
                category.SelectedIndex = 0;
                sort.SelectedIndex = 0;
            };
            toolbar.Controls.Add(reset);
        }
        else
        {
            var hint = AppStyle.Label(
                "Режим просмотра: поиск, фильтрация и сортировка недоступны для вашей роли.", 9f);
            hint.MaximumSize = new Size(760, 0);
            hint.Margin = new Padding(0, 6, 0, 6);
            toolbar.Controls.Add(hint);
        }

        AppStyle.StyleGrid(grid);
        grid.CellFormatting += Grid_CellFormatting;
        grid.CellDoubleClick += (_, _) => EditSelected();
        return toolbar;
    }

    private void LoadCategories()
    {
        category.Items.Clear();
        category.Items.Add("Все категории");
        category.SelectedIndex = 0;
        var table = Db.Query("SELECT name FROM dbo.categories ORDER BY name");
        foreach (DataRow row in table.Rows) category.Items.Add(row["name"]?.ToString() ?? string.Empty);
    }

    private void LoadProducts()
    {
        try
        {
            var conditions = new List<string>();
            var parameters = new List<Microsoft.Data.SqlClient.SqlParameter>();

            var term = search.Text.Trim();
            if (user.CanSearch && term.Length > 0)
            {
                conditions.Add("(name LIKE @term OR article LIKE @term OR description LIKE @term " +
                               "OR category LIKE @term OR manufacturer LIKE @term OR supplier LIKE @term)");
                parameters.Add(Db.P("@term", $"%{term}%"));
            }

            if (user.CanSearch && category.SelectedIndex > 0)
            {
                conditions.Add("category = @category");
                parameters.Add(Db.P("@category", category.Text));
            }

            var orderBy = sort.SelectedIndex switch
            {
                1 => "price",
                2 => "price DESC",
                3 => "stock",
                4 => "stock DESC",
                5 => "discount DESC",
                6 => "name",
                _ => "id"
            };

            var sql = "SELECT id, article, name, category, manufacturer, supplier, price, " +
                      "discount, final_price, stock, unit, image FROM dbo.v_products";
            if (conditions.Count > 0) sql += " WHERE " + string.Join(" AND ", conditions);
            sql += " ORDER BY " + orderBy;

            grid.DataSource = Db.Query(sql, parameters.ToArray());
            if (grid.Columns["id"] is not null) grid.Columns["id"]!.Visible = false;
            if (grid.Columns["unit"] is not null) grid.Columns["unit"]!.Visible = false;
            if (grid.Columns["image"] is not null) grid.Columns["image"]!.Visible = false;
            RenameColumns();
            ApplyColumnWeights();
            ApplySorting();
            count.Text = $"Найдено: {grid.Rows.Count}";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить товары.\n\n" + ex.Message,
                "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Сортировка по щелчку на заголовке доступна только менеджеру и администратору:
    // клиент и гость просматривают товары без сортировки (Приложение 1).
    private void ApplySorting()
    {
        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.SortMode = user.CanSearch
                ? DataGridViewColumnSortMode.Automatic
                : DataGridViewColumnSortMode.NotSortable;
        }
    }

    private void RenameColumns()
    {
        var names = new Dictionary<string, string>
        {
            ["article"] = "Артикул",
            ["name"] = "Наименование",
            ["category"] = "Категория",
            ["manufacturer"] = "Производитель",
            ["supplier"] = "Поставщик",
            ["price"] = "Цена",
            ["discount"] = "Скидка, %",
            ["final_price"] = "Цена со скидкой",
            ["stock"] = "Остаток"
        };
        foreach (var pair in names)
            if (grid.Columns[pair.Key] is not null) grid.Columns[pair.Key]!.HeaderText = pair.Value;
    }

    // Веса колонок считаются от ширины заголовков: иначе «Производитель»
    // и «Остаток» обрезаются. «Наименование» получает запас как основная колонка.
    private void ApplyColumnWeights()
    {
        foreach (DataGridViewColumn column in grid.Columns)
        {
            if (!column.Visible) continue;

            var font = column.HeaderCell.InheritedStyle?.Font
                       ?? grid.ColumnHeadersDefaultCellStyle.Font
                       ?? grid.Font;

            var widest = 0;
            foreach (var word in column.HeaderText.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                widest = Math.Max(widest, TextRenderer.MeasureText(word, font).Width);

            var weight = widest + 18f;
            if (column.Name == "name") weight *= 1.5f;
            column.FillWeight = weight;
        }
    }

    // Скидка больше 15 % выделяется фоном #483D8B на всей строке.
    // Шрифт создаётся один раз, иначе при отрисовке будет утечка ресурсов.
    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (grid.Columns.Count == 0 || e.RowIndex < 0 || e.RowIndex >= grid.Rows.Count) return;
        var discountCell = grid.Rows[e.RowIndex].Cells["discount"];
        if (discountCell?.Value is null) return;
        if (!int.TryParse(discountCell.Value.ToString(), out var discount)) return;
        if (discount <= 15) return;
        if (e.CellStyle is null) return;

        e.CellStyle.BackColor = AppStyle.DiscountOver15;
        e.CellStyle.ForeColor = Color.White;
        e.CellStyle.SelectionBackColor = AppStyle.DiscountOver15;
        e.CellStyle.SelectionForeColor = Color.White;
        if (grid.Columns[e.ColumnIndex]?.DataPropertyName == "discount")
        {
            e.CellStyle.Font = DiscountFont;
        }
    }

    private static readonly Font DiscountFont = AppStyle.Font(10f, FontStyle.Bold);

    // Удаление товара доступно только администратору.
    private void DeleteSelected()
    {
        if (!user.CanEditProducts || grid.CurrentRow is null) return;
        var id = Convert.ToInt32(grid.CurrentRow.Cells["id"].Value);
        var name = grid.CurrentRow.Cells["name"].Value?.ToString() ?? string.Empty;

        var used = Convert.ToInt32(Db.Query(
            "SELECT COUNT(*) AS cnt FROM dbo.order_items WHERE product_id = @id",
            Db.P("@id", id)).Rows[0]["cnt"]);

        var message = $"Удалить товар «{name}»?";
        if (used > 0)
        {
            // Позиции заказов удалятся вместе с товаром (ON DELETE CASCADE).
            message += $"\n\nТовар входит в {used} поз. заказов. Позиции будут удалены из заказов безвозвратно.";
        }

        var confirm = MessageBox.Show(message, "Удаление товара",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (confirm != DialogResult.Yes) return;

        try
        {
            Db.Execute("DELETE FROM dbo.products WHERE id = @id", Db.P("@id", id));
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось удалить товар.\n\n" + ex.Message,
                "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void EditSelected()
    {
        if (!user.CanEditProducts || grid.CurrentRow is null) return;
        var id = Convert.ToInt32(grid.CurrentRow.Cells["id"].Value);
        EditProduct(id);
    }

    private void EditProduct(int? id)
    {
        using var form = new ProductEditForm(id);
        if (form.ShowDialog(this) == DialogResult.OK) LoadProducts();
    }
}
