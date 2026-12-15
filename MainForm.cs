using System.ComponentModel;

namespace RepairWorkshop;

public class MainForm : Form
{
    private readonly BindingList<RepairRequest> _requests = new();
    private readonly DataGridView _grid = new();
    private readonly TextBox _client = new();
    private readonly TextBox _phone = new();
    private readonly TextBox _device = new();
    private readonly TextBox _problem = new();
    private readonly ComboBox _status = new();
    private readonly Label _idLabel = new();
    private int _nextId = 1;

    public MainForm()
    {
        Text = "Ремонтная мастерская — учет заявок";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 560);
        Size = new Size(1100, 680);
        Font = new Font("Segoe UI", 9F);

        BuildInterface();
        foreach (var item in RequestStorage.Load()) _requests.Add(item);
        _nextId = _requests.Count == 0 ? 1 : _requests.Max(x => x.Id) + 1;
        RefreshGrid();
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        Controls.Add(root);

        var header = new Label
        {
            Text = "Учет заявок ремонтной мастерской",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        root.Controls.Add(header, 0, 0);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.MultiSelect = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoGenerateColumns = false;
        _grid.RowHeadersVisible = false;
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "№", DataPropertyName = "Id", Width = 45 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Клиент", DataPropertyName = "Client", Width = 140 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Телефон", DataPropertyName = "Phone", Width = 115 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Устройство", DataPropertyName = "Device", Width = 140 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Неисправность", DataPropertyName = "Problem", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Статус", DataPropertyName = "Status", Width = 120 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата", DataPropertyName = "Created", Width = 95, DefaultCellStyle = { Format = "dd.MM.yyyy" } });
        _grid.SelectionChanged += (_, _) => LoadSelected();
        root.Controls.Add(_grid, 0, 1);

        var bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 10, 0, 0) };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        root.Controls.Add(bottom, 0, 2);

        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 3 };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (int i = 0; i < 3; i++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        AddField(fields, "Клиент:", _client, 0, 0);
        AddField(fields, "Телефон:", _phone, 2, 0);
        AddField(fields, "Устройство:", _device, 0, 1);
        AddField(fields, "Проблема:", _problem, 2, 1);
        _status.DropDownStyle = ComboBoxStyle.DropDownList;
        _status.Items.AddRange(new object[] { "Принята", "В работе", "Готова", "Выдана" });
        _status.SelectedIndex = 0;
        AddField(fields, "Статус:", _status, 0, 2);
        _idLabel.Text = "Новая заявка";
        _idLabel.TextAlign = ContentAlignment.MiddleLeft;
        fields.Controls.Add(_idLabel, 2, 2);
        bottom.Controls.Add(fields, 0, 0);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        bottom.Controls.Add(buttons, 1, 0);
        AddButton(buttons, "Добавить заявку", AddRequest);
        AddButton(buttons, "Сохранить изменения", UpdateRequest);
        AddButton(buttons, "Удалить заявку", DeleteRequest);
        AddButton(buttons, "Очистить поля", ClearFields);
    }

    private static void AddField(TableLayoutPanel panel, string caption, Control input, int col, int row)
    {
        var label = new Label { Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        input.Dock = DockStyle.Fill;
        panel.Controls.Add(label, col, row);
        panel.Controls.Add(input, col + 1, row);
    }

    private static void AddButton(Control parent, string text, Action action)
    {
        var button = new Button { Text = text, Width = 185, Height = 34, Margin = new Padding(3, 2, 3, 5) };
        button.Click += (_, _) => action();
        parent.Controls.Add(button);
    }

    private void RefreshGrid()
    {
        _grid.DataSource = null;
        _grid.DataSource = _requests;
        if (_grid.Rows.Count > 0) _grid.ClearSelection();
    }

    private RepairRequest? SelectedRequest =>
        _grid.CurrentRow?.DataBoundItem as RepairRequest;

    private void LoadSelected()
    {
        var item = SelectedRequest;
        if (item == null) return;
        _client.Text = item.Client;
        _phone.Text = item.Phone;
        _device.Text = item.Device;
        _problem.Text = item.Problem;
        _status.SelectedItem = item.Status;
        _idLabel.Text = $"Заявка № {item.Id}";
    }

    private bool ValidateFields()
    {
        if (string.IsNullOrWhiteSpace(_client.Text) ||
            string.IsNullOrWhiteSpace(_device.Text) ||
            string.IsNullOrWhiteSpace(_problem.Text))
        {
            MessageBox.Show("Заполните поля «Клиент», «Устройство» и «Проблема».",
                "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }
        return true;
    }

    private void AddRequest()
    {
        if (!ValidateFields()) return;
        _requests.Add(new RepairRequest
        {
            Id = _nextId++,
            Client = _client.Text.Trim(),
            Phone = _phone.Text.Trim(),
            Device = _device.Text.Trim(),
            Problem = _problem.Text.Trim(),
            Status = _status.Text,
            Created = DateTime.Today
        });
        SaveAndRefresh();
        ClearFields();
    }

    private void UpdateRequest()
    {
        var item = SelectedRequest;
        if (item == null) { MessageBox.Show("Выберите заявку в таблице."); return; }
        if (!ValidateFields()) return;
        item.Client = _client.Text.Trim();
        item.Phone = _phone.Text.Trim();
        item.Device = _device.Text.Trim();
        item.Problem = _problem.Text.Trim();
        item.Status = _status.Text;
        SaveAndRefresh();
    }

    private void DeleteRequest()
    {
        var item = SelectedRequest;
        if (item == null) { MessageBox.Show("Выберите заявку в таблице."); return; }
        if (MessageBox.Show($"Удалить заявку № {item.Id}?", "Подтверждение",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _requests.Remove(item);
        SaveAndRefresh();
        ClearFields();
    }

    private void SaveAndRefresh()
    {
        try { RequestStorage.Save(_requests.ToList()); RefreshGrid(); }
        catch (Exception ex) { MessageBox.Show("Ошибка сохранения: " + ex.Message); }
    }

    private void ClearFields()
    {
        _grid.ClearSelection();
        _client.Clear(); _phone.Clear(); _device.Clear(); _problem.Clear();
        _status.SelectedIndex = 0;
        _idLabel.Text = "Новая заявка";
    }

    private void InitializeComponent()
    {

    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        RequestStorage.Save(_requests.ToList());
        base.OnFormClosing(e);
    }
}
