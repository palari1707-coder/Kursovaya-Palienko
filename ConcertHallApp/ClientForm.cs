using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ConcertHallApp
{
    public sealed class ClientForm : Form
    {
        private readonly User _user;
        private readonly BookingService _svc = new();
        private List<BookingView> _all = new();

        // Основные элементы управления
        private readonly DataGridView _grid = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoGenerateColumns = true
        };

        private readonly ComboBox _cbStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
        private readonly ComboBox _cbSort = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };
        private readonly TextBox _tbSearch = new() { Width = 220, PlaceholderText = "поиск по названию..." };

        private readonly Button _btnNew = new() { Text = "Создать бронирование", Width = 200, Height = 30, BackColor = System.Drawing.Color.Beige };
        private readonly Button _btnCancel = new() { Text = "Отменить (pending)", Width = 140, Height = 30, BackColor = System.Drawing.Color.Beige };
        private readonly Button _btnRefresh = new() { Text = "Обновить", Width = 90, Height = 30, BackColor = System.Drawing.Color.Beige };

        public ClientForm(User user)
        {
            _user = user;

            // Настройки формы
            Text = $"ЛК клиента — {_user.Name} ({_user.Login})";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 980;
            Height = 560;
            BackColor = System.Drawing.Color.LightBlue;

            // Заполнение фильтров и сортировок
            _cbStatus.Items.AddRange(new object[] { "Все", "pending", "confirmed", "rejected", "canceled" });
            _cbStatus.SelectedIndex = 0;

            _cbSort.Items.AddRange(new object[]
            {
                "Дата начала ↓",
                "Дата начала ↑",
                "Статус",
                "Название"
            });
            _cbSort.SelectedIndex = 0;

            // Верхняя панель с фильтрами и кнопками
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(10), WrapContents = false };
            top.Controls.Add(new Label { Text = "Статус:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            top.Controls.Add(_cbStatus);
            top.Controls.Add(new Label { Text = "Сортировка:", AutoSize = true, Padding = new Padding(12, 8, 0, 0) });
            top.Controls.Add(_cbSort);
            top.Controls.Add(new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(12, 8, 0, 0) });
            top.Controls.Add(_tbSearch);

            top.Controls.Add(_btnNew);
            top.Controls.Add(_btnCancel);
            top.Controls.Add(_btnRefresh);

            Controls.Add(_grid);
            Controls.Add(top);

            // Обработчики событий
            _cbStatus.SelectedIndexChanged += (_, _) => Apply();
            _cbSort.SelectedIndexChanged += (_, _) => Apply();
            _tbSearch.TextChanged += (_, _) => Apply();

            _btnRefresh.Click += (_, _) => LoadData();
            _btnNew.Click += (_, _) => CreateNew();
            _btnCancel.Click += (_, _) => CancelSelected();

            LoadData();
        }

        private void LoadData()
        {
            _all = _svc.GetByUser(_user.UserID);
            Apply();
        }

        private void Apply()
        {
            IEnumerable<BookingView> q = _all;

            var statusFilter = _cbStatus.SelectedItem?.ToString() ?? "Все";
            if (statusFilter != "Все")
                q = q.Where(x => x.Status.Equals(statusFilter, StringComparison.OrdinalIgnoreCase));

            var searchText = _tbSearch.Text.Trim();
            if (!string.IsNullOrWhiteSpace(searchText))
                q = q.Where(x => x.EventName.Contains(searchText, StringComparison.OrdinalIgnoreCase));

            var sortOption = _cbSort.SelectedItem?.ToString() ?? "";
            q = sortOption switch
            {
                "Дата начала ↑" => q.OrderBy(x => x.StartTime),
                "Статус" => q.OrderBy(x => x.Status).ThenByDescending(x => x.StartTime),
                "Название" => q.OrderBy(x => x.EventName).ThenByDescending(x => x.StartTime),
                _ => q.OrderByDescending(x => x.StartTime) // "Дата начала ↓"
            };

            // Ключевое изменение: перевод статусов на русский язык для отображения в таблице
            _grid.DataSource = q.Select(x => new
            {
                Бронирование = x.BookingID,
                Название = x.EventName,
                Начало = x.StartTime,
                Окончание = x.EndTime,
                Статус = x.Status switch
                {
                    "pending" => "Ожидает",
                    "confirmed" => "Подтверждено",
                    "rejected" => "Отклонено",
                    "canceled" => "Отменено",
                    _ => x.Status // Для неизвестных статусов
                },
                Описание = x.Description
            }).ToList();
        }

        private void CreateNew()
        {
            using var f = new Form
            {
                Text = "Новая заявка (client)",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                Width = 520,
                Height = 340,
                BackColor = Color.LightBlue
            };

            var tbEventName = new TextBox { Width = 320 };
            var dtStart = new DateTimePicker { Width = 220, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };
            var dtEnd = new DateTimePicker { Width = 220,Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };
            var tbDescription = new TextBox { Width = 320, Height = 80, Multiline = true, ScrollBars = ScrollBars.Vertical };

            dtStart.Value = DateTime.Now.Date.AddDays(1).AddHours(18);
            dtEnd.Value = DateTime.Now.Date.AddDays(1).AddHours(20);

            var btnOk = new Button { Text = "Отправить", Width = 110,Height = 30, BackColor = Color.Beige, DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "Отмена", Width = 90, Height = 30, BackColor = Color.Beige, DialogResult = DialogResult.Cancel };

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 6 };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            panel.Controls.Add(new Label { Text = "Название", AutoSize = true }, 0, 0);
            panel.Controls.Add(tbEventName, 1, 0);

            panel.Controls.Add(new Label { Text = "Начало", AutoSize = true }, 0, 1);
            panel.Controls.Add(dtStart, 1, 1);

            panel.Controls.Add(new Label { Text = "Окончание", AutoSize = true }, 0, 2);
            panel.Controls.Add(dtEnd, 1, 2);

            panel.Controls.Add(new Label { Text = "Описание", AutoSize = true }, 0, 3);
            panel.Controls.Add(tbDescription, 1, 3);

            var btns = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            btns.Controls.Add(btnOk);
            btns.Controls.Add(btnCancel);
            panel.Controls.Add(btns, 1, 4);

            f.Controls.Add(panel);
            f.AcceptButton = btnOk;
            f.CancelButton = btnCancel;

            if (f.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _svc.CreateClientRequest(
                    _user.UserID,
                    tbEventName.Text.Trim(),
                    dtStart.Value,
                    dtEnd.Value,
                    tbDescription.Text.Trim()
                );
                LoadData();
                MessageBox.Show("Заявка отправлена (pending).", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelSelected()
        {
            if (_grid.CurrentRow == null) return;

            var bookingId = Convert.ToInt32(_grid.CurrentRow.Cells["Бронирование"].Value); // Используем русское имя колонки

            var ok = MessageBox.Show("Отменить выбранную заявку (только pending)?", "Подтверждение",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ok != DialogResult.Yes) return;

            try
            {
                _svc.CancelByClient(bookingId, _user.UserID);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}