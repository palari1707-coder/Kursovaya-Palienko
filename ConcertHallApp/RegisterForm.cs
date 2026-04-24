using System;
using System.Windows.Forms;

namespace ConcertHallApp;

public sealed class RegisterForm : Form
{
    private readonly TextBox _tbLogin = new() { Width = 260 };
    private readonly TextBox _tbName = new() { Width = 260 };
    private readonly TextBox _tbPass1 = new() { Width = 260, UseSystemPasswordChar = true };
    private readonly TextBox _tbPass2 = new() { Width = 260, UseSystemPasswordChar = true };
    private readonly Button _btnOk = new() { Text = "Зарегистрироваться", Width = 160, Height = 30, BackColor = Color.Beige };
    private readonly Button _btnCancel = new() { Text = "Отмена", Width = 90, Height = 30, BackColor = Color.Beige };

    private readonly AuthService _auth;

    public RegisterForm(AuthService auth)
    {
        _auth = auth;

        Text = "Регистрация (роль: client)";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Width = 420;
        Height = 270;
        BackColor = Color.LightBlue;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 2,
            RowCount = 6
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        panel.Controls.Add(new Label { Text = "Логин", AutoSize = true }, 0, 0);
        panel.Controls.Add(_tbLogin, 1, 0);

        panel.Controls.Add(new Label { Text = "Имя", AutoSize = true }, 0, 1);
        panel.Controls.Add(_tbName, 1, 1);

        panel.Controls.Add(new Label { Text = "Пароль", AutoSize = true }, 0, 2);
        panel.Controls.Add(_tbPass1, 1, 2);

        panel.Controls.Add(new Label { Text = "Повтор пароля", AutoSize = true }, 0, 3);
        panel.Controls.Add(_tbPass2, 1, 3);

        var btns = new FlowLayoutPanel { Dock = DockStyle.Fill };
        btns.Controls.Add(_btnOk);
        btns.Controls.Add(_btnCancel);

        panel.Controls.Add(btns, 1, 4);

        Controls.Add(panel);

        _btnCancel.Click += (_, _) => Close();
        _btnOk.Click += (_, _) => DoRegister();

        AcceptButton = _btnOk;
    }

    private void DoRegister()
    {
        var login = _tbLogin.Text.Trim();
        var name = _tbName.Text.Trim();
        var p1 = _tbPass1.Text;
        var p2 = _tbPass2.Text;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(p1))
        {
            MessageBox.Show("Логин и пароль обязательны.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (p1 != p2)
        {
            MessageBox.Show("Пароли не совпадают.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _auth.RegisterClient(login, p1, name);
            MessageBox.Show("Регистрация успешна. Теперь можно войти.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка регистрации", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
