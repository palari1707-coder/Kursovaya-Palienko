using System;
using System.Drawing;
using System.Windows.Forms;

namespace ConcertHallApp;

public sealed class LoginForm : Form
{
    private readonly TextBox _tbLogin = new() { Width = 240 };
    private readonly TextBox _tbPassword = new() { Width = 240, UseSystemPasswordChar = true };
    private readonly Button _btnLogin = new() { Text = "Войти", Width = 110, Height = 30, BackColor = Color.Beige };
    private readonly Button _btnRegister = new() { Text = "Регистрация", Width = 110, Height = 30, BackColor = Color.Beige };

    private readonly AuthService _auth = new();

    public LoginForm()
    {
        Text = "ConcertHallApp — Вход";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Width = 380;
        Height = 220;
        BackColor = Color.LightBlue;

        var lbl1 = new Label { Text = "Логин", AutoSize = true };
        var lbl2 = new Label { Text = "Пароль", AutoSize = true };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 2,
            RowCount = 4
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        panel.Controls.Add(lbl1, 0, 0);
        panel.Controls.Add(_tbLogin, 1, 0);
        panel.Controls.Add(lbl2, 0, 1);
        panel.Controls.Add(_tbPassword, 1, 1);

        var btns = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, Dock = DockStyle.Fill };
        btns.Controls.Add(_btnLogin);
        btns.Controls.Add(_btnRegister);

        panel.Controls.Add(btns, 1, 2);

        Controls.Add(panel);

        _btnLogin.Click += (_, _) => DoLogin();
        _btnRegister.Click += (_, _) =>
        {
            using var rf = new RegisterForm(_auth);
            rf.ShowDialog(this);
        };

        AcceptButton = _btnLogin;
    }

    private void DoLogin()
    {
        var login = _tbLogin.Text.Trim();
        var pass = _tbPassword.Text;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass))
        {
            MessageBox.Show("Введите логин и пароль.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var user = _auth.Login(login, pass);
        if (user == null)
        {
            MessageBox.Show("Неверный логин или пароль.", "Вход", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Hide();
        Form next = user.Role == UserRole.Manager
            ? new ManagerForm(user)
            : new ClientForm(user);

        next.FormClosed += (_, _) => Show();
        next.Show();
        _tbPassword.Text = "";
    }
}
