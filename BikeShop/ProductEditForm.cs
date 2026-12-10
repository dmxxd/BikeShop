using System.Data;
using System.Drawing;

namespace BikeShop;

public sealed class ProductEditForm : Form
{
    private readonly int? productId;
    private readonly TextBox article = AppStyle.TextBox();
    private readonly TextBox name = AppStyle.TextBox();
    private readonly ComboBox type = AppStyle.ComboBox();
    private readonly ComboBox manufacturer = AppStyle.ComboBox();
    private readonly ComboBox supplier = AppStyle.ComboBox();
    private readonly TextBox price = AppStyle.TextBox();
    private readonly NumericUpDown discount = new() { Minimum = 0, Maximum = 100, DecimalPlaces = 0 };
    private readonly NumericUpDown stock = new() { Minimum = 0, Maximum = 100000, DecimalPlaces = 0 };
    private readonly TextBox image = AppStyle.TextBox();
    private readonly Label info = AppStyle.Label("Пропорции изображения не искажаются.", 9f);
    private readonly TextBox description = new()
    {
        Multiline = true,
        ScrollBars = ScrollBars.Vertical,
        Font = AppStyle.Font(10f)
    };
    private readonly PictureBox preview = new()
    {
        Dock = DockStyle.Fill,
        SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = AppStyle.White
    };
    private readonly Label noPhoto = new()
    {
        Text = "Фото не выбрано",
        Dock = DockStyle.Bottom,
        Height = 22,
        TextAlign = ContentAlignment.MiddleCenter,
        ForeColor = AppStyle.Muted,
        BackColor = AppStyle.White,
        Font = AppStyle.Font(9f),
        Visible = false
    };

    public ProductEditForm(int? id)
    {
        productId = id;
        Text = id.HasValue ? "Редактирование товара" : "Добавление товара";
        Icon = LoginForm.LoadIcon();
        AppStyle.Prepare(this, new Size(900, 690));
        StartPosition = FormStartPosition.CenterParent;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ColumnCount = 2,
            RowCount = 1
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(BuildFields(), 0, 0);
        layout.Controls.Add(BuildPreview(), 1, 0);
        Controls.Add(layout);
        AppStyle.Finish(this, new Size(820, 620));
    }

    /// <summary>
    /// Поля формы. Высота каждой строки вычисляется по шрифту, поэтому при
    /// масштабировании 125–200 % подписи и поля не обрезаются.
    /// </summary>
    private Control BuildFields()
    {
        var fields = AppStyle.FieldPanel(38, 62);

        AppStyle.AddFieldRow(fields, "Артикул *", article);
        AppStyle.AddFieldRow(fields, "Наименование *", name);
        AppStyle.AddFieldRow(fields, "Категория *", type);
        AppStyle.AddFieldRow(fields, "Производитель *", manufacturer);
        AppStyle.AddFieldRow(fields, "Поставщик *", supplier);
        AppStyle.AddFieldRow(fields, "Цена *", price);
        AppStyle.AddFieldRow(fields, "Скидка, %", discount);
        AppStyle.AddFieldRow(fields, "Остаток, шт.", stock);

        var row = fields.RowCount++;
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
        var caption = AppStyle.Label("Описание", 9f);
        caption.Dock = DockStyle.Fill;
        caption.TextAlign = ContentAlignment.MiddleLeft;
        caption.Margin = new Padding(0, 6, 8, 6);
        description.Dock = DockStyle.Fill;
        description.Margin = new Padding(0, 6, 0, 6);
        fields.Controls.Add(caption, 0, row);
        fields.Controls.Add(description, 1, row);

        AppStyle.AddFieldRow(fields, "Фото", image);

        var browseRow = fields.RowCount++;
        fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var browse = AppStyle.Button("Выбрать фото", false, 160);
        browse.Click += (_, _) => BrowseImage();
        browse.Anchor = AnchorStyles.Left;
        browse.Margin = new Padding(0, 4, 0, 4);
        fields.Controls.Add(browse, 1, browseRow);

        // Строка-распорка, чтобы поля прижимались к верху панели.
        var spacer = fields.RowCount++;
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return fields;
    }

    private Control BuildPreview()
    {
        var right = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Margin = new Padding(0)
        };
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 240));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var caption = AppStyle.Label("Фото товара", 9f, true);
        caption.Margin = new Padding(0, 0, 0, 6);

        // Карточка фотографии: белое поле с тонкой рамкой, изображение вписывается
        // целиком (Zoom), поэтому пропорции и цвета исходного файла не меняются.
        var frame = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppStyle.White,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 0, 10)
        };
        frame.Paint += (_, e) => ControlPaint.DrawBorder(
            e.Graphics, frame.ClientRectangle, AppStyle.Border, ButtonBorderStyle.Solid);
        frame.Controls.Add(preview);
        frame.Controls.Add(noPhoto);
        noPhoto.BringToFront();

        info.Text = "Изображение вписывается целиком, пропорции и цвета не меняются.";
        info.MaximumSize = new Size(320, 0);
        info.Margin = new Padding(0, 0, 0, 8);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = true,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0)
        };
        var save = AppStyle.Button("Сохранить", true, 150);
        save.Click += (_, _) => Save();
        var cancel = AppStyle.Button("Отмена", false, 120);
        cancel.DialogResult = DialogResult.Cancel;
        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);

        right.Controls.Add(caption, 0, 0);
        right.Controls.Add(frame, 0, 1);
        right.Controls.Add(info, 0, 2);
        right.Controls.Add(new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) }, 0, 3);
        right.Controls.Add(buttons, 0, 4);

        AcceptButton = save;
        CancelButton = cancel;
        Load += (_, _) => LoadData();
        return right;
    }

    private void LoadData()
    {
        try
        {
            FillCombo(type, "SELECT name FROM dbo.categories ORDER BY name");
            FillCombo(manufacturer, "SELECT name FROM dbo.manufacturers ORDER BY name");
            FillCombo(supplier, "SELECT name FROM dbo.suppliers ORDER BY name");

            if (!productId.HasValue)
            {
                ShowPreview(string.Empty);
                return;
            }
            var table = Db.Query(
                "SELECT p.article, p.name, c.name AS category, m.name AS manufacturer, " +
                "s.name AS supplier, p.price, p.discount, p.stock, p.description, p.image " +
                "FROM dbo.products p LEFT JOIN dbo.categories c ON c.id = p.category_id " +
                "LEFT JOIN dbo.manufacturers m ON m.id = p.manufacturer_id " +
                "LEFT JOIN dbo.suppliers s ON s.id = p.supplier_id WHERE p.id = @id",
                Db.P("@id", productId.Value));
            if (table.Rows.Count == 0) return;
            var row = table.Rows[0];
            article.Text = row["article"].ToString();
            name.Text = row["name"].ToString();
            type.Text = row["category"].ToString();
            manufacturer.Text = row["manufacturer"].ToString();
            supplier.Text = row["supplier"].ToString();
            price.Text = Convert.ToDecimal(row["price"]).ToString("0.00");
            discount.Value = Convert.ToInt32(row["discount"]);
            stock.Value = Convert.ToInt32(row["stock"]);
            description.Text = row["description"].ToString();
            image.Text = row["image"].ToString();
            ShowPreview(image.Text);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить данные товара.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void FillCombo(ComboBox combo, string sql)
    {
        combo.Items.Clear();
        foreach (DataRow row in Db.Query(sql).Rows) combo.Items.Add(row[0]?.ToString() ?? string.Empty);
        if (combo.Items.Count > 0) combo.SelectedIndex = 0;
    }

    private void BrowseImage()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            image.Text = dialog.FileName;
            ShowPreview(dialog.FileName);
        }
    }

    private void ShowPreview(string path)
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "Resources", "products");
        var resolved = Path.Combine(folder, path);
        var source = File.Exists(path) ? path : File.Exists(resolved) ? resolved : null;

        preview.Image?.Dispose();
        preview.Image = null;
        noPhoto.Visible = false;

        if (source is not null)
        {
            preview.SizeMode = PictureBoxSizeMode.Zoom;
            preview.Image = Image.FromFile(source);
            return;
        }

        // Фото не задано — уменьшенная заглушка из набора ресурсов задания.
        var placeholderPath = Path.Combine(folder, "picture.png");
        if (!File.Exists(placeholderPath)) return;

        using var placeholder = Image.FromFile(placeholderPath);
        var scale = DeviceDpi / 96f;
        var height = (int)Math.Round(72 * scale);
        var width = (int)Math.Round(height * placeholder.Width / (double)placeholder.Height);
        preview.SizeMode = PictureBoxSizeMode.CenterImage;
        preview.Image = new Bitmap(placeholder, new Size(width, height));
        noPhoto.Visible = true;
        noPhoto.BringToFront();
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(article.Text) || string.IsNullOrWhiteSpace(name.Text) ||
            type.SelectedItem is null || manufacturer.SelectedItem is null || supplier.SelectedItem is null)
        {
            MessageBox.Show("Заполните все обязательные поля.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!decimal.TryParse(price.Text, out var amount) || amount < 0)
        {
            MessageBox.Show("Цена должна быть неотрицательным числом.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var imageName = string.IsNullOrWhiteSpace(image.Text)
                ? string.Empty
                : Path.GetFileName(image.Text);

            var sql = productId.HasValue
                ? "UPDATE dbo.products SET article=@article, name=@name, category_id=(SELECT id FROM dbo.categories WHERE name=@category), " +
                  "manufacturer_id=(SELECT id FROM dbo.manufacturers WHERE name=@manufacturer), " +
                  "supplier_id=(SELECT id FROM dbo.suppliers WHERE name=@supplier), price=@price, " +
                  "discount=@discount, stock=@stock, description=@description, image=@image WHERE id=@id"
                : "INSERT dbo.products (article, name, category_id, manufacturer_id, supplier_id, price, discount, stock, description, image) " +
                  "VALUES (@article, @name, (SELECT id FROM dbo.categories WHERE name=@category), " +
                  "(SELECT id FROM dbo.manufacturers WHERE name=@manufacturer), " +
                  "(SELECT id FROM dbo.suppliers WHERE name=@supplier), @price, @discount, @stock, @description, @image)";

            var parameters = new[]
            {
                Db.P("@article", article.Text.Trim()),
                Db.P("@name", name.Text.Trim()),
                Db.P("@category", type.Text),
                Db.P("@manufacturer", manufacturer.Text),
                Db.P("@supplier", supplier.Text),
                Db.P("@price", amount),
                Db.P("@discount", (int)discount.Value),
                Db.P("@stock", (int)stock.Value),
                Db.P("@description", description.Text),
                Db.P("@image", imageName)
            };
            if (productId.HasValue) parameters = parameters.Append(Db.P("@id", productId.Value)).ToArray();
            Db.Execute(sql, parameters);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить товар.\n\n" + ex.Message,
                "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
