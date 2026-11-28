namespace YMH219.KeyEventLogger;

internal sealed class MainForm : Form
{
    private readonly KeyLoggerSession _session = new();
    private readonly ListBox _eventList;
    private readonly Label _status;
    private readonly Label _count;
    private readonly Panel _captureArea;

    public MainForm()
    {
        Text = "Key Event Logger | YMH 219";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(820, 640);
        MinimumSize = new Size(720, 560);
        BackColor = Color.FromArgb(18, 25, 43);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10F);
        KeyPreview = true;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(28), ColumnCount = 1, RowCount = 4, BackColor = BackColor };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = BackColor };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        root.Controls.Add(header, 0, 0);
        var titleStack = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        titleStack.Controls.Add(new Label { Text = "KEY EVENT LOGGER", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 18F, FontStyle.Bold) });
        titleStack.Controls.Add(new Label { Text = "Eğitsel tuş olayı izleyicisi · YMH 219", AutoSize = true, ForeColor = Color.FromArgb(155, 171, 197), Font = new Font("Segoe UI", 9F) });
        header.Controls.Add(titleStack, 0, 0);
        _status = new Label { Text = "● DURDURULDU", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(255, 119, 131), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
        header.Controls.Add(_status, 1, 0);

        _captureArea = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 39, 61), BorderStyle = BorderStyle.FixedSingle, TabStop = true, Cursor = Cursors.IBeam };
        _captureArea.Controls.Add(new Label { Text = "TUŞ ALANI", AutoSize = true, ForeColor = Color.FromArgb(108, 214, 191), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(18, 14) });
        _captureArea.Controls.Add(new Label { Text = "Kaydı başlatın, bu alana tıklayın ve tuşlara basın. Yalnızca tuş adları ve zaman kaydedilir.", AutoSize = false, ForeColor = Color.FromArgb(210, 220, 234), Font = new Font("Segoe UI", 10F), Location = new Point(18, 42), Size = new Size(680, 42) });
        _captureArea.Click += (_, _) => _captureArea.Focus();
        root.Controls.Add(_captureArea, 0, 1);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 8, 0, 0) };
        Button start = CreateButton("BAŞLAT", Color.FromArgb(29, 154, 119));
        Button stop = CreateButton("DURDUR", Color.FromArgb(57, 69, 93));
        Button clear = CreateButton("TEMİZLE", Color.FromArgb(57, 69, 93));
        Button save = CreateButton("TXT KAYDET", Color.FromArgb(108, 92, 231));
        start.Click += (_, _) => { _session.Start(); UpdateStatus(); _captureArea.Focus(); };
        stop.Click += (_, _) => { _session.Stop(); UpdateStatus(); };
        save.Click += (_, _) => SaveEvents();
        actions.Controls.AddRange([start, stop, clear, save]);
        _count = new Label { Text = "0 olay", AutoSize = true, ForeColor = Color.FromArgb(155, 171, 197), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Margin = new Padding(15, 10, 0, 0) };
        actions.Controls.Add(_count);
        root.Controls.Add(actions, 0, 2);

        var listCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 39, 61), Padding = new Padding(16) };
        listCard.Controls.Add(new Label { Text = "SON TUŞ OLAYLARI", AutoSize = true, ForeColor = Color.FromArgb(155, 171, 197), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Dock = DockStyle.Top, Height = 28 });
        _eventList = new ListBox { Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 32, 51), ForeColor = Color.FromArgb(225, 233, 245), BorderStyle = BorderStyle.None, Font = new Font("Consolas", 11F), IntegralHeight = false };
        clear.Click += (_, _) => { _session.Clear(); _eventList.Items.Clear(); UpdateCount(); };
        listCard.Controls.Add(_eventList);
        root.Controls.Add(listCard, 0, 3);

        KeyDown += OnKeyDown;
        Shown += (_, _) => _captureArea.Focus();
    }

    private static Button CreateButton(string text, Color color)
    {
        var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(100, 36), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 9, 0), Padding = new Padding(6, 0, 6, 0) };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        KeyEventRecord? entry = _session.Record(e.KeyCode);
        if (entry is null)
            return;
        _eventList.Items.Insert(0, entry.ToString());
        if (_eventList.Items.Count > 500)
            _eventList.Items.RemoveAt(_eventList.Items.Count - 1);
        UpdateCount();
    }

    private void UpdateStatus()
    {
        _status.Text = _session.IsRecording ? "● KAYIT AÇIK · SADECE BU PENCERE" : "● DURDURULDU";
        _status.ForeColor = _session.IsRecording ? Color.FromArgb(78, 220, 172) : Color.FromArgb(255, 119, 131);
    }

    private void UpdateCount() => _count.Text = $"{_session.Events.Count} olay";

    internal void PrepareDemoScreenshot()
    {
        _session.Start();
        UpdateStatus();
        foreach (Keys key in new[] { Keys.Space, Keys.A, Keys.Enter, Keys.Left })
            _eventList.Items.Insert(0, _session.Record(key)!.ToString());
        UpdateCount();
    }

    private void SaveEvents()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Tuş olaylarını kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"key-events-{DateTime.Now:yyyyMMdd-HHmm}.txt",
            DefaultExt = "txt",
            AddExtension = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            File.WriteAllLines(dialog.FileName, _session.Events.Select(entry => entry.ToString()));
            MessageBox.Show(this, "Kayıtlar seçtiğiniz dosyaya yazıldı.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Dosya kaydedilemedi: {ex.Message}", "Kaydetme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
