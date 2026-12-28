using System.Drawing;
using System.Windows.Forms;

namespace RussianTelegraphLanguage;

public sealed class MainForm : Form
{
    private readonly TextAnalyzer _analyzer = new();
    private readonly TextGenerator _generator = new();

    private readonly TextBox _sourceText = new();
    private readonly DataGridView _statisticsGrid = new();
    private readonly TabControl _workspaceTabs = new();
    private readonly ComboBox _variantSelector = new();
    private readonly RichTextBox _resultText = new();
    private readonly Label _statusLabel = new();
    private readonly Label _letterCountLabel = new();
    private readonly Label _resultLengthLabel = new();
    private readonly Button _generateButton = new();

    private TextStatistics? _statistics;
    private readonly Dictionary<string, string> _generatedResults = new();

    private static readonly Color Background = Color.FromArgb(13, 18, 30);
    private static readonly Color Surface = Color.FromArgb(22, 30, 46);
    private static readonly Color SurfaceRaised = Color.FromArgb(29, 39, 58);
    private static readonly Color InputBackground = Color.FromArgb(11, 17, 29);
    private static readonly Color Accent = Color.FromArgb(111, 121, 255);
    private static readonly Color AccentHover = Color.FromArgb(132, 140, 255);
    private static readonly Color Green = Color.FromArgb(45, 190, 140);
    private static readonly Color Foreground = Color.FromArgb(237, 241, 249);
    private static readonly Color Muted = Color.FromArgb(145, 158, 180);
    private static readonly Color Border = Color.FromArgb(48, 61, 84);

    private const string Placeholder = "Вставьте или введите исходный текст на русском языке...";

    public MainForm()
    {
        Text = "Телеграф · Анализ текста";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 680);
        Size = new Size(1320, 840);
        BackColor = Background;
        ForeColor = Foreground;
        Font = new Font("Segoe UI", 9.5F);
        AutoScaleMode = AutoScaleMode.Font;
        BuildInterface();
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Background,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(26, 20, 26, 14)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        Controls.Add(root);

        root.Controls.Add(BuildHeader(), 0, 0);

        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Background,
            Margin = new Padding(0)
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61));
        root.Controls.Add(body, 0, 1);

        body.Controls.Add(BuildInputCard(), 0, 0);
        body.Controls.Add(BuildWorkspaceCard(), 1, 0);

        var statusPanel = new Panel { Dock = DockStyle.Fill, BackColor = Background };
        var statusDot = new Panel
        {
            BackColor = Green,
            Size = new Size(7, 7),
            Location = new Point(2, 13)
        };
        _statusLabel.Text = "Готово к работе · Введите исходный текст для начала анализа";
        _statusLabel.ForeColor = Muted;
        _statusLabel.AutoSize = true;
        _statusLabel.Location = new Point(17, 7);
        statusPanel.Controls.Add(statusDot);
        statusPanel.Controls.Add(_statusLabel);
        root.Controls.Add(statusPanel, 0, 2);
    }

    private Control BuildHeader()
    {
        var header = new Panel { Dock = DockStyle.Fill, BackColor = Background };
        var eyebrow = new Label
        {
            Text = "ЛАБОРАТОРНАЯ РАБОТА  ·  ТЕОРИЯ ИНФОРМАЦИИ",
            ForeColor = AccentHover,
            Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(1, 0)
        };
        var title = new Label
        {
            Text = "Анализ телеграфного текста",
            ForeColor = Foreground,
            Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(0, 20)
        };
        var subtitle = new Label
        {
            Text = "Частоты букв · вероятностные модели · генерация последовательностей",
            ForeColor = Muted,
            Font = new Font("Segoe UI", 9F),
            AutoSize = true,
            Location = new Point(2, 55)
        };
        header.Controls.Add(eyebrow);
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        return header;
    }

    private Control BuildInputCard()
    {
        var card = CreateCard();
        card.Margin = new Padding(0, 0, 12, 0);
        card.Padding = new Padding(18);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Surface,
            ColumnCount = 1,
            RowCount = 6,
            Margin = new Padding(0)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        card.Controls.Add(layout);

        layout.Controls.Add(SectionHeading("01", "Исходные данные"), 0, 0);

        _sourceText.Dock = DockStyle.Fill;
        _sourceText.Multiline = true;
        _sourceText.AcceptsReturn = true;
        _sourceText.AcceptsTab = true;
        _sourceText.ScrollBars = ScrollBars.Vertical;
        _sourceText.BorderStyle = BorderStyle.FixedSingle;
        _sourceText.BackColor = InputBackground;
        _sourceText.ForeColor = Muted;
        _sourceText.Font = new Font("Consolas", 10.5F);
        _sourceText.Text = Placeholder;
        _sourceText.Margin = new Padding(0, 4, 0, 8);
        _sourceText.GotFocus += (_, _) =>
        {
            if (_sourceText.Text == Placeholder)
            {
                _sourceText.Clear();
                _sourceText.ForeColor = Foreground;
            }
        };
        _sourceText.LostFocus += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_sourceText.Text))
            {
                _sourceText.Text = Placeholder;
                _sourceText.ForeColor = Muted;
            }
        };
        layout.Controls.Add(_sourceText, 0, 1);

        _letterCountLabel.Text = "РУССКИХ БУКВ:  —";
        _letterCountLabel.ForeColor = Muted;
        _letterCountLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        _letterCountLabel.TextAlign = ContentAlignment.MiddleLeft;
        layout.Controls.Add(_letterCountLabel, 0, 2);

        var analyzeButton = CreateButton("Анализировать текст", Accent);
        analyzeButton.Click += (_, _) => AnalyzeSource();
        layout.Controls.Add(analyzeButton, 0, 3);

        _generateButton.Text = "Сгенерировать варианты";
        StyleButton(_generateButton, Green);
        _generateButton.Enabled = false;
        _generateButton.Margin = new Padding(0, 4, 0, 4);
        _generateButton.Click += (_, _) => GenerateAll();
        layout.Controls.Add(_generateButton, 0, 4);

        var clearButton = new Button
        {
            Text = "Очистить данные",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceRaised,
            ForeColor = Muted,
            Font = new Font("Segoe UI Semibold", 9F),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 4, 0, 0)
        };
        clearButton.FlatAppearance.BorderColor = Border;
        clearButton.FlatAppearance.BorderSize = 1;
        clearButton.Click += (_, _) => ClearAll();
        layout.Controls.Add(clearButton, 0, 5);

        return card;
    }

    private Control BuildWorkspaceCard()
    {
        var card = CreateCard();
        card.Margin = new Padding(12, 0, 0, 0);
        card.Padding = new Padding(16);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Surface,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        card.Controls.Add(layout);

        layout.Controls.Add(SectionHeading("02", "Рабочая область"), 0, 0);

        _workspaceTabs.Dock = DockStyle.Fill;
        _workspaceTabs.Font = new Font("Segoe UI Semibold", 9F);
        _workspaceTabs.Padding = new Point(14, 5);
        _workspaceTabs.Controls.Add(BuildStatisticsPage());
        _workspaceTabs.Controls.Add(BuildGenerationPage());
        layout.Controls.Add(_workspaceTabs, 0, 1);
        return card;
    }

    private TabPage BuildStatisticsPage()
    {
        var page = CreateTab("Частоты букв");
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(8, 12, 8, 8),
            BackColor = Surface
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var description = new Label
        {
            Text = "Распределение букв в исходном тексте",
            ForeColor = Muted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9F)
        };
        layout.Controls.Add(description, 0, 0);

        ConfigureStatisticsGrid();
        layout.Controls.Add(_statisticsGrid, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    private TabPage BuildGenerationPage()
    {
        var page = CreateTab("Генерация");
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(8, 12, 8, 8),
            BackColor = Surface
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        var selectorPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Surface,
            Margin = new Padding(0)
        };
        selectorPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        selectorPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        selectorPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        selectorPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var variantLabel = new Label
        {
            Text = "ВАРИАНТ МОДЕЛИ",
            ForeColor = Muted,
            Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        selectorPanel.Controls.Add(variantLabel, 0, 0);
        selectorPanel.SetColumnSpan(variantLabel, 2);

        _variantSelector.Dock = DockStyle.Fill;
        _variantSelector.DropDownStyle = ComboBoxStyle.DropDownList;
        _variantSelector.FlatStyle = FlatStyle.Flat;
        _variantSelector.BackColor = InputBackground;
        _variantSelector.ForeColor = Foreground;
        _variantSelector.Font = new Font("Segoe UI", 9.5F);
        _variantSelector.SelectedIndexChanged += (_, _) => ShowSelectedResult();
        selectorPanel.Controls.Add(_variantSelector, 0, 1);

        var copyButton = CreateButton("Копировать", SurfaceRaised);
        copyButton.Click += (_, _) =>
        {
            if (!string.IsNullOrEmpty(_resultText.Text))
                Clipboard.SetText(_resultText.Text);
        };
        selectorPanel.Controls.Add(copyButton, 1, 1);
        layout.Controls.Add(selectorPanel, 0, 0);

        _resultText.Dock = DockStyle.Fill;
        _resultText.ReadOnly = true;
        _resultText.BorderStyle = BorderStyle.FixedSingle;
        _resultText.BackColor = InputBackground;
        _resultText.ForeColor = Color.FromArgb(167, 243, 208);
        _resultText.Font = new Font("Consolas", 12F);
        _resultText.WordWrap = true;
        _resultText.Margin = new Padding(0, 4, 0, 8);
        _resultText.Text = "Сначала выполните анализ исходного текста, затем нажмите «Сгенерировать варианты».";
        _resultText.ForeColor = Muted;
        layout.Controls.Add(_resultText, 0, 1);

        _resultLengthLabel.Text = "ДЛИНА РЕЗУЛЬТАТА: —";
        _resultLengthLabel.ForeColor = Muted;
        _resultLengthLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        _resultLengthLabel.TextAlign = ContentAlignment.MiddleLeft;
        layout.Controls.Add(_resultLengthLabel, 0, 2);

        page.Controls.Add(layout);
        return page;
    }

    private void ConfigureStatisticsGrid()
    {
        _statisticsGrid.Dock = DockStyle.Fill;
        _statisticsGrid.BackgroundColor = Surface;
        _statisticsGrid.BorderStyle = BorderStyle.None;
        _statisticsGrid.EnableHeadersVisualStyles = false;
        _statisticsGrid.ColumnHeadersHeight = 38;
        _statisticsGrid.RowTemplate.Height = 30;
        _statisticsGrid.ColumnHeadersDefaultCellStyle.BackColor = SurfaceRaised;
        _statisticsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Foreground;
        _statisticsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        _statisticsGrid.DefaultCellStyle.BackColor = Surface;
        _statisticsGrid.DefaultCellStyle.ForeColor = Foreground;
        _statisticsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 65, 96);
        _statisticsGrid.DefaultCellStyle.SelectionForeColor = Foreground;
        _statisticsGrid.DefaultCellStyle.Padding = new Padding(8, 2, 8, 2);
        _statisticsGrid.GridColor = Border;
        _statisticsGrid.RowHeadersVisible = false;
        _statisticsGrid.AllowUserToAddRows = false;
        _statisticsGrid.AllowUserToDeleteRows = false;
        _statisticsGrid.ReadOnly = true;
        _statisticsGrid.MultiSelect = false;
        _statisticsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _statisticsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _statisticsGrid.Columns.Clear();
        _statisticsGrid.Columns.Add("Letter", "Буква");
        _statisticsGrid.Columns.Add("Count", "Количество");
        _statisticsGrid.Columns.Add("Probability", "Вероятность");
        _statisticsGrid.Columns[0].FillWeight = 24;
        _statisticsGrid.Columns[1].FillWeight = 36;
        _statisticsGrid.Columns[2].FillWeight = 40;
    }

    private void AnalyzeSource()
    {
        string text = GetSourceText();
        if (string.IsNullOrWhiteSpace(text) || TextAnalyzer.Normalize(text).Length == 0)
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

        _letterCountLabel.Text = $"РУССКИХ БУКВ:  {_statistics.TotalLetters:N0}";
        _generateButton.Enabled = true;
        _generatedResults.Clear();
        _variantSelector.Items.Clear();
        _resultText.Clear();
        _resultLengthLabel.Text = "ДЛИНА РЕЗУЛЬТАТА: —";
        _statusLabel.Text = $"Анализ завершён · найдено {_statistics.TotalLetters:N0} русских букв";
        _workspaceTabs.SelectedIndex = 0;
    }

    private void GenerateAll()
    {
        if (_statistics is null)
            return;

        string source = GetSourceText();
        _generatedResults.Clear();

        _generatedResults["А · Равновероятная модель"] = _generator.GenerateUniform(200);
        _generatedResults["Б · По частотам букв"] = _generator.GenerateByFrequencies(_statistics, 200);
        _generatedResults["В · Контекст из 1 буквы"] =
            _generator.GenerateMarkov(source, 1, 200, _statistics);

        for (int order = 2; order <= 20; order++)
        {
            _generatedResults[$"Г · Контекст из {order} букв"] =
                _generator.GenerateMarkov(source, order, 200, _statistics);
        }

        _variantSelector.SelectedIndexChanged -= VariantSelectorChanged;
        _variantSelector.Items.Clear();
        foreach (string name in _generatedResults.Keys)
            _variantSelector.Items.Add(name);
        _variantSelector.SelectedIndexChanged += VariantSelectorChanged;

        if (_variantSelector.Items.Count > 0)
            _variantSelector.SelectedIndex = 0;

        _workspaceTabs.SelectedIndex = 1;
        _statusLabel.Text = "Генерация завершена · подготовлено 22 варианта по 200 символов";
    }

    private void VariantSelectorChanged(object? sender, EventArgs e) => ShowSelectedResult();

    private void ShowSelectedResult()
    {
        if (_variantSelector.SelectedItem is not string key ||
            !_generatedResults.TryGetValue(key, out string? result))
            return;

        _resultText.ForeColor = Color.FromArgb(167, 243, 208);
        _resultText.Text = result;
        _resultLengthLabel.Text = $"ДЛИНА РЕЗУЛЬТАТА:  {result.Length} / 200 СИМВОЛОВ";
        _resultLengthLabel.ForeColor = result.Length == 200 ? Green : Color.FromArgb(248, 170, 90);
    }

    private void ClearAll()
    {
        _sourceText.Clear();
        _sourceText.ForeColor = Foreground;
        _statistics = null;
        _statisticsGrid.Rows.Clear();
        _generatedResults.Clear();
        _variantSelector.Items.Clear();
        _resultText.Text = "Сначала введите исходный текст и выполните анализ.";
        _resultText.ForeColor = Muted;
        _letterCountLabel.Text = "РУССКИХ БУКВ:  —";
        _resultLengthLabel.Text = "ДЛИНА РЕЗУЛЬТАТА: —";
        _generateButton.Enabled = false;
        _workspaceTabs.SelectedIndex = 0;
        _statusLabel.Text = "Данные очищены · можно начать новый анализ";
    }

    private string GetSourceText() =>
        _sourceText.Text == Placeholder ? string.Empty : _sourceText.Text;

    private Panel CreateCard() => new()
    {
        Dock = DockStyle.Fill,
        BackColor = Surface,
        BorderStyle = BorderStyle.FixedSingle
    };

    private Control SectionHeading(string number, string title)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Surface };
        var index = new Label
        {
            Text = number,
            ForeColor = AccentHover,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(0, 10)
        };
        var label = new Label
        {
            Text = title,
            ForeColor = Foreground,
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(31, 7)
        };
        panel.Controls.Add(index);
        panel.Controls.Add(label);
        return panel;
    }

    private TabPage CreateTab(string title) => new(title)
    {
        BackColor = Surface,
        ForeColor = Foreground,
        Padding = new Padding(2)
    };

    private Button CreateButton(string text, Color color)
    {
        var button = new Button { Text = text };
        StyleButton(button, color);
        return button;
    }

    private void StyleButton(Button button, Color color)
    {
        button.Dock = DockStyle.Fill;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = color == Accent ? AccentHover : ControlPaint.Light(color, 0.12F);
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
        button.Height = 40;
        button.Margin = new Padding(0);
    }
}
