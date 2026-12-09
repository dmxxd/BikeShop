using System.Drawing;

namespace BikeShop;

/// <summary>Палитра, шрифт и общие элементы оформления из руководства по стилю.</summary>
internal static class AppStyle
{
    public static readonly Color White = ColorTranslator.FromHtml("#FFFFFF");
    public static readonly Color Secondary = ColorTranslator.FromHtml("#6A5ACD");
    public static readonly Color Accent = ColorTranslator.FromHtml("#4B0082");
    public static readonly Color DiscountOver15 = ColorTranslator.FromHtml("#483D8B");
    public static readonly Color Border = ColorTranslator.FromHtml("#D8D3EA");
    public static readonly Color Surface = ColorTranslator.FromHtml("#F4F1FB");
    public static readonly Color Text = ColorTranslator.FromHtml("#1F1B2E");
    public static readonly Color Muted = ColorTranslator.FromHtml("#6B6580");

    /// <summary>Базовая шкала разметки: все размеры задаются для 96 DPI.</summary>
    public const int BaseDpi = 96;

    public static Font Font(float size = 10f, FontStyle style = FontStyle.Regular)
        => new("Arial", size, style);

    /// <summary>
    /// Настройка формы до сборки разметки. Размеры задаются в единицах 96 DPI,
    /// масштабирование выполняет <see cref="Finish"/>.
    /// </summary>
    public static void Prepare(Form form, Size clientSize)
    {
        form.AutoScaleMode = AutoScaleMode.None;
        form.Font = Font();
        form.BackColor = White;
        form.ClientSize = clientSize;
        form.StartPosition = FormStartPosition.CenterScreen;
    }

    /// <summary>
    /// Вызывается последним в конструкторе формы: растягивает собранную
    /// разметку под текущий DPI монитора. Шрифты заданы в пунктах и в
    /// масштабировании не нуждаются.
    /// </summary>
    public static void Finish(Form form, Size minimumSize)
    {
        var factor = ScaleFactor(form);
        if (Math.Abs(factor - 1f) > 0.001f)
        {
            form.Scale(new SizeF(factor, factor));
        }

        form.MinimumSize = new Size(
            (int)Math.Round(minimumSize.Width * factor),
            (int)Math.Round(minimumSize.Height * factor));
        form.Load += (_, _) => ClampToWorkArea(form);
        form.DpiChanged += (_, e) => Rescale(form, e.DeviceDpiNew / (float)e.DeviceDpiOld);
    }

    /// <summary>Множитель текущего DPI относительно базовых 96 DPI.</summary>
    public static float ScaleFactor(Control control)
        => control.DeviceDpi / (float)BaseDpi;

    /// <summary>Масштабирует отдельную ветку контролов, созданную после старта формы.</summary>
    public static void ScaleTree(Control control)
    {
        var factor = ScaleFactor(control);
        if (Math.Abs(factor - 1f) > 0.001f)
        {
            control.Scale(new SizeF(factor, factor));
        }
    }

    private static void Rescale(Form form, float factor)
    {
        if (factor <= 0 || Math.Abs(factor - 1f) < 0.001f) return;
        form.Scale(new SizeF(factor, factor));
        form.MinimumSize = new Size(
            (int)Math.Round(form.MinimumSize.Width * factor),
            (int)Math.Round(form.MinimumSize.Height * factor));
    }

    /// <summary>
    /// Ограничивает окно рабочей областью монитора: при высоком DPI форма,
    /// рассчитанная на 96 DPI, иначе окажется больше экрана.
    /// </summary>
    private static void ClampToWorkArea(Form form)
    {
        var area = Screen.FromControl(form).WorkingArea;
        var width = Math.Min(form.Width, area.Width);
        var height = Math.Min(form.Height, area.Height);
        if (width == form.Width && height == form.Height) return;
        form.Size = new Size(width, height);
        form.Location = new Point(
            area.Left + (area.Width - width) / 2,
            area.Top + (area.Height - height) / 2);
    }

    public static Button Button(string text, bool primary = true, int width = 150)
    {
        var button = new Button
        {
            Text = text,
            Font = Font(10f, FontStyle.Bold),
            Size = new Size(width, 40),
            MinimumSize = new Size(width, 40),
            AutoSize = false,
            FlatStyle = FlatStyle.Flat,
            BackColor = primary ? Accent : White,
            ForeColor = primary ? White : Accent,
            Cursor = Cursors.Hand,
            Margin = new Padding(6, 0, 6, 0)
        };
        button.FlatAppearance.BorderColor = primary ? Accent : Secondary;
        button.FlatAppearance.BorderSize = primary ? 0 : 1;
        return button;
    }

    public static Label Label(string text, float size = 10f, bool bold = false)
        => new()
        {
            Text = text,
            Font = Font(size, bold ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = bold ? Accent : Text,
            AutoSize = true,
            Margin = new Padding(0, 2, 0, 2)
        };

    public static TextBox TextBox()
        => new() { Font = Font(10f), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 2, 0, 2) };

    public static ComboBox ComboBox()
        => new() { Font = Font(10f), DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 2, 0, 2) };

    public static DataGridView Grid()
        => new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = White,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            Font = Font(10f),
            Margin = new Padding(0)
        };

    /// <summary>
    /// Строка «подпись — поле» с автоматической высотой: при любом DPI
    /// текст не обрезается, потому что высота считается по шрифту.
    /// </summary>
    public static void AddFieldRow(TableLayoutPanel panel, string caption, Control control, float captionSize = 9f)
    {
        var row = panel.RowCount++;
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var label = Label(caption, captionSize);
        label.Dock = DockStyle.Fill;
        label.TextAlign = ContentAlignment.MiddleLeft;
        label.Margin = new Padding(0, 6, 8, 6);
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 6, 0, 6);
        if (control is ComboBox combo) combo.DropDownStyle = ComboBoxStyle.DropDownList;
        panel.Controls.Add(label, 0, row);
        panel.Controls.Add(control, 1, row);
    }

    /// <summary>Панель с колонками «подпись/поле» и вертикальной прокруткой.</summary>
    public static TableLayoutPanel FieldPanel(int labelPercent = 38, int fieldPercent = 62)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 0,
            AutoScroll = true,
            Padding = new Padding(0, 0, 8, 0),
            Margin = new Padding(0)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, labelPercent));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, fieldPercent));
        return panel;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.ColumnHeadersDefaultCellStyle.BackColor = Surface;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Accent;
        grid.ColumnHeadersDefaultCellStyle.Font = Font(10f, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.RowTemplate.Height = 32;
        grid.DefaultCellStyle.SelectionBackColor = Surface;
        grid.DefaultCellStyle.SelectionForeColor = Text;
    }
}
