using System;
using System.Linq;
using System.Windows.Forms;

namespace ConcertHallApp;

public sealed class BookingEditForm : Form
{
    private readonly NumericUpDown _numUserId = new() { Minimum = 1, Maximum = 1000000, Width = 120 };
    private readonly TextBox _tbEvent = new() { Width = 320 };
    private readonly DateTimePicker _dtStart = new() { Width = 220, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };
    private readonly DateTimePicker _dtEnd = new() { Width = 220, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };
    private readonly ComboBox _cbStatus = new() { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _tbDesc = new() { Width = 320, Height = 80, Multiline = true, ScrollBars = ScrollBars.Vertical };
    private readonly Button _btnSave = new() { Text = "Сохранить", Width = 110, Height = 30, BackColor = Color.Beige };
    private readonly Button _btnCancel = new() { Text = "Отмена", Width = 90, Height = 30, BackColor = Color.Beige };

    private readonly BookingService _svc;
    private readonly User _manager;
    private readonly BookingView? _editing;

    public BookingEditForm(BookingService svc, User manager, BookingView? editing = null)
    {
        _svc = svc;
        _manager = manager;
        _editing = editing;

        Text = editing == null ? "Добавить бронирование" : "Редактировать бронирование";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Width = 520;
        Height = 380;
        BackColor = Color.LightBlue;

        _cbStatus.Items.AddRange(new object[] { "pending", "confirmed", "rejected", "canceled" });
        _cbStatus.SelectedItem = "confirmed";

        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 7 };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        panel.Controls.Add(new Label { Text = "UserID (клиент)", AutoSize = true }, 0, 0);
        panel.Controls.Add(_numUserId, 1, 0);

        panel.Controls.Add(new Label { Text = "Название", AutoSize = true }, 0, 1);
        panel.Controls.Add(_tbEvent, 1, 1);

        panel.Controls.Add(new Label { Text = "Начало", AutoSize = true }, 0, 2);
        panel.Controls.Add(_dtStart, 1, 2);

        panel.Controls.Add(new Label { Text = "Окончание", AutoSize = true }, 0, 3);
        panel.Controls.Add(_dtEnd, 1, 3);

        panel.Controls.Add(new Label { Text = "Статус", AutoSize = true }, 0, 4);
        panel.Controls.Add(_cbStatus, 1, 4);

        panel.Controls.Add(new Label { Text = "Описание", AutoSize = true }, 0, 5);
        panel.Controls.Add(_tbDesc, 1, 5);

        var btns = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        btns.Controls.Add(_btnSave);
        btns.Controls.Add(_btnCancel);
        panel.Controls.Add(btns, 1, 6);

        Controls.Add(panel);

        _btnCancel.Click += (_, _) => Close();
        _btnSave.Click += (_, _) => Save();

        if (editing != null)
        {
            _numUserId.Value = editing.UserID;
            _tbEvent.Text = editing.EventName;
            _dtStart.Value = editing.StartTime;
            _dtEnd.Value = editing.EndTime;
            _cbStatus.SelectedItem = editing.Status;
            _tbDesc.Text = editing.Description;
        }
        else
        {
            // default: tomorrow
            _dtStart.Value = DateTime.Now.Date.AddDays(1).AddHours(18);
            _dtEnd.Value = DateTime.Now.Date.AddDays(1).AddHours(20);
        }
    }

    private void Save()
    {
        var uid = (int)_numUserId.Value;
        var ev = _tbEvent.Text.Trim();
        var start = _dtStart.Value;
        var end = _dtEnd.Value;
        var status = _cbStatus.SelectedItem?.ToString() ?? "pending";
        var desc = _tbDesc.Text.Trim();

        if (string.IsNullOrWhiteSpace(ev))
        {
            MessageBox.Show("Введите название мероприятия.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (_editing == null)
            {
                _svc.CreateManagerBooking(uid, ev, start, end, desc, status, _manager.UserID);
            }
            else
            {
                _svc.UpdateManagerBooking(_editing.BookingID, uid, ev, start, end, desc, status, _manager.UserID);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
