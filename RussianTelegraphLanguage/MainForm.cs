using System.Drawing;
using System.Windows.Forms;

namespace RussianTelegraphLanguage;

public sealed class MainForm : Form
{
    private readonly TextAnalyzer _analyzer = new();
    private readonly TextGenerator _generator = new();

    private readonly TextBox _sourceText = new();
    private readonly DataGridView _statisticsGrid = new();
    private readonly TabControl _resultTabs = new();
    private readonly Label _statusLabel = new();
    private readonly Label _totalLettersLabel = new();
    private readonly Button _analyzeButton = new();
    private readonly Button _generateButton = new();

    private TextStatistics? _statistics;

    private readonly Color _background = Color.FromArgb(17, 24, 39);
    private readonly Color _surface = Color.FromArgb(31, 41, 55);
    private readonly Color _surfaceLight = Color.FromArgb(55, 65, 81);
    private readonly Color _accent = Color.FromArgb(99, 102, 241);
    private readonly Color _textColor = Color.FromArgb(243, 244, 246);
    private readonly Color _muted = Color.FromArgb(156, 163, 175);

    public MainForm()
    {
        Text = "Анализ русского телеграфного текста";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1050, 700);
        Size = new Size(1380, 900);
        BackColor = _background;
        ForeColor = _textColor;
        Font = new Font("Segoe UI", 10F);
        BuildInterface();
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = _background,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(24)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        Controls.Add(root);

        var header = new Panel { Dock = DockStyle.Fill, BackColor = _background };
        var title = new Label
        {
            Text = "АНАЛИЗ ТЕЛЕГРАФНОГО ТЕКСТА",
            Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold),
            ForeColor = _textColor,
            AutoSize = true,
            Location = new Point(0, 2)
        };
        var subtitle = new Label
        {
            Text = "Частотный анализ букв и генерация последовательностей",
            Font = new Font("Segoe UI", 10F),
            ForeColor = _muted,
            AutoSize = true,
            Location = new Point(2, 43)
        };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        root.Controls.Add(header, 0, 0);

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = _background
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        root.Controls.Add(content, 0, 1);

        BuildSourcePanel(content);
        BuildResultsPanel(content);

        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.Text = "Готово. Вставьте исходный текст и нажмите «Анализировать».";
        _statusLabel.ForeColor = _muted;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        _statusLabel.Padding = new Padding(2, 8, 0, 0);
        root.Controls.Add(_statusLabel, 0, 2);
    }

    private void BuildSourcePanel(TableLayoutPanel parent)
    {
        var panel = CreateCard();
        panel.Margin = new Padding(0, 0, 12, 0);
        panel.Padding = new Padding(18);
        parent.Controls.Add(panel, 0, 0);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = _surface
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        panel.Controls.Add(layout);

        layout.Controls.Add(CreateSectionTitle("Исходный текст"), 0, 0);

        _sourceText.Dock = DockStyle.Fill;
        _sourceText.Multiline = true;
        _sourceText.AcceptsReturn = true;
        _sourceText.AcceptsTab = true;
        _sourceText.ScrollBars = ScrollBars.Vertical;
        _sourceText.BorderStyle = BorderStyle.FixedSingle;
        _sourceText.BackColor = Color.FromArgb(15, 23, 42);
        _sourceText.ForeColor = _textColor;
        _sourceText.Font = new Font("Consolas", 11F);
        _sourceText.Text = "Вставьте сюда исходный текст на русском языке...";
        _sourceText.ForeColor = _muted;
        _sourceText.GotFocus += (_, _) =>
        {
            if (_sourceText.Text == "Вставьте сюда исходный текст на русском языке...")
            {
                _sourceText.Clear();
                _sourceText.ForeColor = _textColor;
            }
        };
        layout.Controls.Add(_sourceText, 0, 1);

        var buttons = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(0, 8, 0, 0)
        };
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        _analyzeButton.Text = "Анализировать";
        StyleButton(_analyzeButton, _accent);
        _analyzeButton.Click += (_, _) => AnalyzeSource();

        var clearButton = new Button { Text = "Очистить" };
        StyleButton(clearButton, _surfaceLight);
        clearButton.Margin = new Padding(8, 0, 0, 0);
        clearButton.Click += (_, _) => ClearAll();

        buttons.Controls.Add(_analyzeButton, 0, 0);
        buttons.Controls.Add(clearButton, 1, 0);
        layout.Controls.Add(buttons, 0, 2);

        _generateButton.Text = "Сгенерировать все варианты";
        StyleButton(_generateButton, Color.FromArgb(16, 185, 129));
        _generateButton.Dock = DockStyle.Fill;
        _generateButton.Enabled = false;
        _generateButton.Click += (_, _) => GenerateAll();
        layout.Controls.Add(_generateButton, 0, 3);

        _totalLettersLabel.Text = "Количество русских букв: 0";
        _totalLettersLabel.ForeColor = _muted;
        _totalLettersLabel.TextAlign = ContentAlignment.MiddleLeft;
        layout.Controls.Add(_totalLettersLabel, 0, 4);
    }

    private void BuildResultsPanel(TableLayoutPanel parent)
    {
        var panel = CreateCard();
        panel.Margin = new Padding(12, 0, 0, 0);
        panel.Padding = new Padding(16);
        parent.Controls.Add(panel, 1, 0);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = _surface
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(layout);

        layout.Controls.Add(CreateSectionTitle("Результаты и статистика"), 0, 0);

        _resultTabs.Dock = DockStyle.Fill;
        _resultTabs.Font = new Font("Segoe UI", 9.5F);
        _resultTabs.Appearance = TabAppearance.Normal;
        _resultTabs.Controls.Add(CreateStatisticsTab());
        layout.Controls.Add(_resultTabs, 0, 1);
    }

    private TabPage CreateStatisticsTab()
    {
        var page = CreateTab("Вероятности букв");
        _statisticsGrid.Dock = DockStyle.Fill;
        _statisticsGrid.BackgroundColor = _surface;
        _statisticsGrid.BorderStyle = BorderStyle.None;
        _statisticsGrid.EnableHeadersVisualStyles = false;
        _statisticsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
        _statisticsGrid.ColumnHeadersDefaultCellStyle.ForeColor = _textColor;
        _statisticsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        _statisticsGrid.DefaultCellStyle.BackColor = _surface;
        _statisticsGrid.DefaultCellStyle.ForeColor = _textColor;
        _statisticsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(67, 56, 202);
        _statisticsGrid.DefaultCellStyle.SelectionForeColor = Color.White;
        _statisticsGrid.GridColor = _surfaceLight;
        _statisticsGrid.RowHeadersVisible = false;
        _statisticsGrid.AllowUserToAddRows = false;
        _statisticsGrid.AllowUserToDeleteRows = false;
        _statisticsGrid.ReadOnly = true;
        _statisticsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _statisticsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _statisticsGrid.Columns.Add("Letter", "Буква");
        _statisticsGrid.Columns.Add("Count", "Количество");
        _statisticsGrid.Columns.Add("Probability", "Вероятность");
        page.Controls.Add(_statisticsGrid);
        return page;
    }

    private void AnalyzeSource()
    {
        string text = _sourceText.Text;
        if (string.IsNullOrWhiteSpace(text) ||
            text == "Вставьте сюда исходный текст на русском языке..." ||
            TextAnalyzer.Normalize(text).Length == 0)
        {
            MessageBox.Show("Введите исходный текст, содержащий русские буквы.",
                "Нет исходного текста", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _statistics = _analyzer.Analyze(text);
        _statisticsGrid.Rows.Clear();

        foreach (var item in _statistics.LetterFrequencies)
        {
            _statisticsGrid.Rows.Add(
                item.Key,
                item.Value.Count,
                item.Value.Probability.ToString("P4"));
        }

        _totalLettersLabel.Text = $"Количество русских букв: {_statistics.TotalLetters}";
        _generateButton.Enabled = true;
        _statusLabel.Text = $"Анализ завершён. Найдено {_statistics.TotalLetters} русских букв.";
        _resultTabs.SelectedIndex = 0;
    }

    private void GenerateAll()
    {
        if (_statistics is null)
            return;

        string source = _sourceText.Text;
        _resultTabs.TabPages.Clear();
        _resultTabs.TabPages.Add(CreateStatisticsTab());

        AddResultTab("А · Равновероятно", _generator.GenerateUniform(200),
            "Каждая буква русского алфавита имеет одинаковую вероятность.");
        AddResultTab("Б · По частотам", _generator.GenerateByFrequencies(_statistics, 200),
            "Вероятности букв рассчитаны по введённому исходному тексту.");
        AddResultTab("В · Контекст 1", _generator.GenerateMarkov(source, 1, 200, _statistics),
            "Следующая буква выбирается по найденному продолжению контекста из одной буквы.");

        for (int order = 2; order <= 20; order++)
        {
            AddResultTab($"Г · Контекст {order}", 
                _generator.GenerateMarkov(source, order, 200, _statistics),
                $"Используется контекст из {order} последних букв с поиском продолжения в исходном тексте.");
        }

        _statusLabel.Text = "Генерация завершена. Каждый вариант содержит ровно 200 букв.";
        _resultTabs.SelectedIndex = 1;
    }

    private void AddResultTab(string title, string result, string description)
    {
        var page = CreateTab(title);
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(10),
            BackColor = _surface
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        var info = new Label
        {
            Text = description,
            Dock = DockStyle.Fill,
            ForeColor = _muted,
            TextAlign = ContentAlignment.MiddleLeft
        };
        layout.Controls.Add(info, 0, 0);

        var output = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(15, 23, 42),
            ForeColor = Color.FromArgb(167, 243, 208),
            Font = new Font("Consolas", 12F),
            Text = result,
            WordWrap = true
        };
        layout.Controls.Add(output, 0, 1);

        var footer = new Panel { Dock = DockStyle.Fill };
        var lengthLabel = new Label
        {
            Text = $"Длина результата: {result.Length} символов",
            Dock = DockStyle.Left,
            Width = 260,
            ForeColor = result.Length == 200 ? Color.FromArgb(52, 211, 153) : Color.Orange,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var copyButton = new Button { Text = "Копировать" };
        StyleButton(copyButton, _surfaceLight);
        copyButton.Dock = DockStyle.Right;
        copyButton.Width = 130;
        copyButton.Click += (_, _) => Clipboard.SetText(result);
        footer.Controls.Add(lengthLabel);
        footer.Controls.Add(copyButton);
        layout.Controls.Add(footer, 0, 2);

        page.Controls.Add(layout);
        _resultTabs.TabPages.Add(page);
    }

    private void ClearAll()
    {
        _sourceText.Clear();
        _sourceText.ForeColor = _textColor;
        _statistics = null;
        _statisticsGrid.Rows.Clear();
        _resultTabs.TabPages.Clear();
        _resultTabs.TabPages.Add(CreateStatisticsTab());
        _totalLettersLabel.Text = "Количество русских букв: 0";
        _generateButton.Enabled = false;
        _statusLabel.Text = "Данные очищены. Введите новый исходный текст.";
    }

    private Panel CreateCard() => new()
    {
        Dock = DockStyle.Fill,
        BackColor = _surface,
        BorderStyle = BorderStyle.FixedSingle
    };

    private Label CreateSectionTitle(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        ForeColor = _textColor,
        Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleLeft
    };

    private TabPage CreateTab(string text) => new(text)
    {
        BackColor = _surface,
        ForeColor = _textColor,
        Padding = new Padding(4)
    };

    private void StyleButton(Button button, Color color)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
        button.Dock = DockStyle.Fill;
        button.Height = 38;
        button.Margin = new Padding(0, 0, 8, 0);
    }
}
