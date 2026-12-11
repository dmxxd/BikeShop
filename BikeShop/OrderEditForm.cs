using System.Data;
using Microsoft.Data.SqlClient;

namespace BikeShop;

public sealed class OrderEditForm : Form
{
    private readonly int? orderId;
    private readonly ComboBox client = AppStyle.ComboBox();
    private readonly ComboBox pickup = AppStyle.ComboBox();
    private readonly ComboBox status = AppStyle.ComboBox();
    private readonly TextBox code = AppStyle.TextBox();
    private readonly DateTimePicker orderDate = new() { Format = DateTimePickerFormat.Short, Width = 180 };
    private readonly DateTimePicker deliveryDate = new() { Format = DateTimePickerFormat.Short, Width = 180 };
    private readonly CheckBox noDate = new() { Text = "не указана", AutoSize = true };
    private readonly DataGridView items = AppStyle.Grid();
    private readonly DataTable products = new();

    public OrderEditForm(int? id)
    {
        orderId = id;
        Text = id.HasValue ? $"Заказ № {id}" : "Новый заказ";
        Icon = LoginForm.LoadIcon();
        AppStyle.Prepare(this, new Size(980, 700));
        StartPosition = FormStartPosition.CenterParent;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        root.Controls.Add(BuildHeader(), 0, 0);
        root.Controls.Add(BuildDates(), 0, 1);
        root.Controls.Add(BuildItemsHeader(), 0, 2);
        root.Controls.Add(BuildItemsGrid(), 0, 3);
        root.Controls.Add(BuildButtons(), 0, 4);
        Controls.Add(root);
        AppStyle.Finish(this, new Size(880, 620));
        Load += (_, _) => LoadData();
    }

    // Верхняя часть формы: номер, даты, пункт выдачи, клиент, код и статус.
    private Control BuildHeader()
    {
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(16, 12, 16, 4),
            Margin = new Padding(0)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        for (var i = 0; i < 4; i++) header.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        AddCell(header, 0, 0, AppStyle.Label("Авторизированный клиент *", 9f), client);
        AddCell(header, 1, 0, AppStyle.Label("Статус заказа *", 9f), status);
        AddCell(header, 0, 1, AppStyle.Label("Пункт выдачи *", 9f), pickup);
        AddCell(header, 1, 1, AppStyle.Label("Код получения *", 9f), code);
        return header;
    }

    private static void AddCell(TableLayoutPanel panel, int column, int row, Label caption, Control field)
    {
        caption.Dock = DockStyle.Fill;
        caption.TextAlign = ContentAlignment.MiddleLeft;
        caption.Margin = new Padding(column == 0 ? 0 : 8, 4, 0, 0);
        field.Dock = DockStyle.Fill;
        field.Margin = new Padding(column == 0 ? 0 : 8, 0, 0, 6);
        panel.Controls.Add(caption, column, row * 2);
        panel.Controls.Add(field, column, row * 2 + 1);
    }

    private Control BuildDates()
    {
        var dates = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(16, 0, 16, 4),
            Margin = new Padding(0)
        };
        dates.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        dates.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        dates.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        dates.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var orderCaption = AppStyle.Label("Дата заказа", 9f);
        orderCaption.Dock = DockStyle.Fill;
        orderCaption.Margin = new Padding(0, 4, 0, 0);

        noDate.CheckedChanged += (_, _) => orderDate.Enabled = !noDate.Checked;
        noDate.Margin = new Padding(8, 0, 0, 0);
        var datePanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Margin = new Padding(0, 0, 0, 6)
        };
        datePanel.Controls.Add(orderDate);
        datePanel.Controls.Add(noDate);

        var deliveryCaption = AppStyle.Label("Дата доставки *", 9f);
        deliveryCaption.Dock = DockStyle.Fill;
        deliveryCaption.Margin = new Padding(8, 4, 0, 0);
        deliveryDate.Dock = DockStyle.Fill;
        deliveryDate.Margin = new Padding(8, 0, 0, 6);

        dates.Controls.Add(orderCaption, 0, 0);
        dates.Controls.Add(datePanel, 0, 1);
        dates.Controls.Add(deliveryCaption, 1, 0);
        dates.Controls.Add(deliveryDate, 1, 1);
        return dates;
    }

    private Control BuildItemsHeader()
    {
        var header = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(16, 4, 16, 4),
            Margin = new Padding(0)
        };
        var title = AppStyle.Label("Состав заказа", 12f, true);
        title.Margin = new Padding(0, 8, 12, 0);
        header.Controls.Add(title);

        var addItem = AppStyle.Button("Добавить товар", false, 150);
        addItem.Margin = new Padding(0, 4, 8, 4);
        addItem.Click += (_, _) => AddItemRow();
        header.Controls.Add(addItem);

        var removeItem = AppStyle.Button("Удалить позицию", false, 160);
        removeItem.Margin = new Padding(0, 4, 0, 4);
        removeItem.Click += (_, _) => RemoveItemRow();
        header.Controls.Add(removeItem);
        return header;
    }

    private Control BuildItemsGrid()
    {
        AppStyle.StyleGrid(items);
        items.ReadOnly = false;
        items.AllowUserToAddRows = false;
        items.CellValidating += Items_CellValidating;
        items.Dock = DockStyle.Fill;
        items.Margin = new Padding(16, 0, 16, 8);
        return items;
    }

    private Control BuildButtons()
    {
        var bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = true,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(16, 4, 16, 12),
            Margin = new Padding(0)
        };
        var save = AppStyle.Button("Сохранить", true, 150);
        save.Click += (_, _) => Save();
        var cancel = AppStyle.Button("Отмена", false, 120);
        cancel.DialogResult = DialogResult.Cancel;
        bottom.Controls.Add(save);
        bottom.Controls.Add(cancel);
        AcceptButton = save;
        CancelButton = cancel;
        return bottom;
    }

    private void LoadData()
    {
        try
        {
            FillCombo(client, "SELECT id, full_name FROM dbo.users WHERE role_id = 3 ORDER BY full_name");
            FillCombo(pickup, "SELECT id, address FROM dbo.pickup_points ORDER BY id");
            FillCombo(status, "SELECT id, name FROM dbo.order_statuses ORDER BY id");

            products.Columns.Add("id", typeof(int));
            products.Columns.Add("article", typeof(string));
            products.Columns.Add("name", typeof(string));
            foreach (DataRow row in Db.Query("SELECT id, article, name FROM dbo.products ORDER BY name").Rows)
                products.Rows.Add(row["id"], row["article"], row["name"]);

            var productColumn = new DataGridViewComboBoxColumn
            {
                HeaderText = "Товар",
                DataPropertyName = "product_id",
                DataSource = products,
                DisplayMember = "name",
                ValueMember = "id",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 70
            };
            items.Columns.Add(productColumn);
            items.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Количество",
                DataPropertyName = "quantity",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 30
            });

            if (!orderId.HasValue) return;
            var order = Db.Query("SELECT client_id, pickup_point_id, status_id, code, order_date, delivery_date FROM dbo.orders WHERE id = @id",
                Db.P("@id", orderId.Value));
            if (order.Rows.Count == 0) return;
            var row0 = order.Rows[0];
            client.SelectedValue = row0["client_id"];
            pickup.SelectedValue = row0["pickup_point_id"];
            status.SelectedValue = row0["status_id"];
            code.Text = row0["code"].ToString();
            if (row0["order_date"] is DBNull) noDate.Checked = true;
            else orderDate.Value = Convert.ToDateTime(row0["order_date"]);
            deliveryDate.Value = Convert.ToDateTime(row0["delivery_date"]);

            var details = Db.Query("SELECT product_id, quantity FROM dbo.order_items WHERE order_id = @id", Db.P("@id", orderId.Value));
            foreach (DataRow row in details.Rows)
                items.Rows.Add(row["product_id"], row["quantity"]);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить заказ.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FillCombo(ComboBox combo, string sql)
    {
        combo.Items.Clear();
        var table = Db.Query(sql);
        combo.DataSource = table;
        combo.DisplayMember = table.Columns[1].ColumnName;
        combo.ValueMember = table.Columns[0].ColumnName;
    }

    // Один товар — одна строка заказа (в order_items первичный ключ «заказ + товар»).
    // Поэтому повторное нажатие добавляет следующий свободный товар, а если все уже
    // в списке — увеличивает количество первой позиции.
    private void AddItemRow()
    {
        var used = new HashSet<int>();
        foreach (DataGridViewRow row in items.Rows)
        {
            if (row.IsNewRow) continue;
            if (row.Cells[0].Value is not null) used.Add(Convert.ToInt32(row.Cells[0].Value));
        }

        foreach (DataRow product in products.Rows)
        {
            var id = Convert.ToInt32(product["id"]);
            if (used.Contains(id)) continue;
            items.Rows.Add(id, 1);
            items.CurrentCell = items.Rows[items.Rows.Count - 1].Cells[1];
            return;
        }

        if (items.Rows.Count > 0)
        {
            var first = items.Rows[0];
            first.Cells[1].Value = Convert.ToInt32(first.Cells[1].Value ?? 1) + 1;
            items.CurrentCell = first.Cells[1];
        }
    }

    private void RemoveItemRow()
    {
        if (items.CurrentRow is not null && !items.CurrentRow.IsNewRow) items.Rows.Remove(items.CurrentRow);
    }

    private void Items_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        if (e.ColumnIndex == 1 && (!int.TryParse(e.FormattedValue?.ToString(), out var qty) || qty <= 0))
        {
            e.Cancel = true;
            MessageBox.Show("Количество должно быть целым положительным числом.",
                "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Save()
    {
        if (client.SelectedValue is null || pickup.SelectedValue is null || status.SelectedValue is null)
        {
            MessageBox.Show("Заполните клиента, пункт выдачи и статус.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!int.TryParse(code.Text, out var codeValue))
        {
            MessageBox.Show("Код получения должен быть целым числом.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (items.Rows.Count == 0)
        {
            MessageBox.Show("Добавьте хотя бы один товар в заказ.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var connection = new SqlConnection(Db.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            int id;
            if (orderId.HasValue)
            {
                id = orderId.Value;
                using var cmd = new SqlCommand(
                    "UPDATE dbo.orders SET order_date=@od, delivery_date=@dd, pickup_point_id=@pp, " +
                    "client_id=@client, code=@code, status_id=@status WHERE id=@id", connection, transaction);
                cmd.Parameters.AddWithValue("@od", noDate.Checked ? DBNull.Value : (object)orderDate.Value.Date);
                cmd.Parameters.AddWithValue("@dd", deliveryDate.Value.Date);
                cmd.Parameters.AddWithValue("@pp", pickup.SelectedValue!);
                cmd.Parameters.AddWithValue("@client", client.SelectedValue!);
                cmd.Parameters.AddWithValue("@code", codeValue);
                cmd.Parameters.AddWithValue("@status", status.SelectedValue!);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                using var clear = new SqlCommand("DELETE FROM dbo.order_items WHERE order_id=@id", connection, transaction);
                clear.Parameters.AddWithValue("@id", id);
                clear.ExecuteNonQuery();
            }
            else
            {
                using var cmd = new SqlCommand(
                    "INSERT dbo.orders (order_date, delivery_date, pickup_point_id, client_id, code, status_id) " +
                    "VALUES (@od, @dd, @pp, @client, @code, @status); SELECT SCOPE_IDENTITY();", connection, transaction);
                cmd.Parameters.AddWithValue("@od", noDate.Checked ? DBNull.Value : (object)orderDate.Value.Date);
                cmd.Parameters.AddWithValue("@dd", deliveryDate.Value.Date);
                cmd.Parameters.AddWithValue("@pp", pickup.SelectedValue!);
                cmd.Parameters.AddWithValue("@client", client.SelectedValue!);
                cmd.Parameters.AddWithValue("@code", codeValue);
                cmd.Parameters.AddWithValue("@status", status.SelectedValue!);
                id = Convert.ToInt32(cmd.ExecuteScalar());
            }

            // Объединяем одинаковые товары: в order_items ключ «заказ + товар».
            var positions = new List<KeyValuePair<int, int>>();
            var totals = new Dictionary<int, int>();
            foreach (DataGridViewRow row in items.Rows)
            {
                if (row.IsNewRow) continue;
                var productId = Convert.ToInt32(row.Cells[0].Value);
                var quantity = Convert.ToInt32(row.Cells[1].Value ?? 1);
                if (quantity <= 0) throw new InvalidOperationException("Количество должно быть положительным.");

                if (totals.TryGetValue(productId, out var already))
                {
                    totals[productId] = already + quantity;
                }
                else
                {
                    totals[productId] = quantity;
                    positions.Add(new KeyValuePair<int, int>(productId, quantity));
                }
            }

            foreach (var position in positions)
            {
                using var cmd = new SqlCommand(
                    "INSERT dbo.order_items (order_id, product_id, quantity) VALUES (@id, @product, @qty)",
                    connection, transaction);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@product", position.Key);
                cmd.Parameters.AddWithValue("@qty", totals[position.Key]);
                cmd.ExecuteNonQuery();
            }

            transaction.Commit();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить заказ.\n\n" + ex.Message,
                "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
