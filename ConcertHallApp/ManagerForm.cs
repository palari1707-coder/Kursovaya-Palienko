using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ConcertHallApp
{
    public sealed class ManagerForm : Form
    {
        private readonly User _manager;
        private readonly BookingService _svc = new();
        private List<BookingView> _all = new();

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

        private readonly Button _btnAdd = new() { Text = "Добавить", Width = 90, Height = 30, BackColor = System.Drawing.Color.Beige };
        private readonly Button _btnEdit = new() { Text = "Изменить", Width = 90, Height = 30, BackColor = System.Drawing.Color.Beige };
        private readonly Button _btnDelete = new() { Text = "Удалить", Width = 90, Height = 30, BackColor = System.Drawing.Color.Beige };
        private readonly Button _btnApprove = new() { Text = "Подтвердить", Width = 110, Height = 30, BackColor = System.Drawing.Color.Beige };
        private readonly Button _btnReject = new() { Text = "Отклонить", Width = 110, Height = 30, BackColor = System.Drawing.Color.Beige };
        private readonly Button _btnRefresh = new() { Text = "Обновить", Width = 90, Height = 30, BackColor = System.Drawing.Color.Beige };

        public ManagerForm(User manager)
        {
            _manager = manager;

            Text = $"ЛК менеджера — {_manager.Name} ({_manager.Login})";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 1100;
            Height = 600;
            BackColor = System.Drawing.Color.LightBlue;

            _cbStatus.Items.AddRange(new object[] { "Все", "pending", "confirmed", "rejected", "canceled" });
            _cbStatus.SelectedIndex = 0;

            _cbSort.Items.AddRange(new object[]
            {
                "Дата начала ↓",
                "Дата начала ↑",
                "Статус",
                "Название",
                "Клиент"
            });
            _cbSort.SelectedIndex = 0;

            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(10), WrapContents = false };
            top.Controls.Add(new Label { Text = "Статус:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            top.Controls.Add(_cbStatus);
            top.Controls.Add(new Label { Text = "Сортировка:", AutoSize = true, Padding = new Padding(12, 8, 0, 0) });
            top.Controls.Add(_cbSort);
            top.Controls.Add(new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(12, 8, 0, 0) });
            top.Controls.Add(_tbSearch);

            top.Controls.Add(_btnAdd);
            top.Controls.Add(_btnEdit);
            top.Controls.Add(_btnDelete);
            top.Controls.Add(_btnApprove);
            top.Controls.Add(_btnReject);
            top.Controls.Add(_btnRefresh);

            Controls.Add(_grid);
            Controls.Add(top);

            _cbStatus.SelectedIndexChanged += (_, _) => Apply();
            _cbSort.SelectedIndexChanged += (_, _) => Apply();
            _tbSearch.TextChanged += (_, _) => Apply();

            _btnRefresh.Click += (_, _) => LoadData();
            _btnAdd.Click += (_, _) => AddBooking();
            _btnEdit.Click += (_, _) => EditBooking();
            _btnDelete.Click += (_, _) => DeleteBooking();
            _btnApprove.Click += (_, _) => ApproveSelected();
            _btnReject.Click += (_, _) => RejectSelected();

            LoadData();
        }

        private void LoadData()
        {
            _all = _svc.GetAll();
            Apply();
        }

        private int? SelectedBookingId()
        {
            if (_grid.CurrentRow == null) return null;
            // Обращаемся к колонке по русскому названию
            return Convert.ToInt32(_grid.CurrentRow.Cells["Бронирование"].Value);
        }

        private BookingView? FindSelected()
        {
            var id = SelectedBookingId();
            if (id == null) return null;
            return _all.FirstOrDefault(x => x.BookingID == id.Value);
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
                "Клиент" => q.OrderBy(x => x.Client).ThenByDescending(x => x.StartTime),
                _ => q.OrderByDescending(x => x.StartTime) // "Дата начала ↓"
            };

            // Ключевое изменение: перевод статусов на русский язык для отображения в таблице
            // и использование русских названий колонок для корректной работы SelectedBookingId()
            _grid.DataSource = q.Select(x => new
            {
                Бронирование = x.BookingID,
                Клиент = x.Client,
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

        private void AddBooking()
        {
            using var f = new BookingEditForm(_svc, _manager);
            if (f.ShowDialog(this) == DialogResult.OK) LoadData();
        }

        private void EditBooking()
        {
            var sel = FindSelected();
            if (sel == null) return;

            using var f = new BookingEditForm(_svc, _manager, sel);
            if (f.ShowDialog(this) == DialogResult.OK) LoadData();
        }

        private void DeleteBooking()
        {
            var id = SelectedBookingId();
            if (id == null) return;

            var ok = MessageBox.Show("Удалить выбранное бронирование?", "Подтверждение",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;

            try
            {
                _svc.Delete(id.Value);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApproveSelected()
        {
            var sel = FindSelected();
            if (sel == null) return;

            var ok = MessageBox.Show("Подтвердить выбранную заявку?", "Подтверждение",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;

            try
            {
                _svc.Approve(sel.BookingID, sel.StartTime, sel.EndTime, _manager.UserID);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка подтверждения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RejectSelected()
        {
            var sel = FindSelected();
            if (sel == null) return;

            var reason = ReasonPrompt.Ask(this, "Причина отказа", "Укажите причину (будет добавлена в описание):");
            if (reason == null) return;

            try
            {
                _svc.Reject(sel.BookingID, _manager.UserID, reason);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка отказа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}