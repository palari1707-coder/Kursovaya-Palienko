using System;
using System.Windows.Forms;

namespace ConcertHallApp;

public static class ReasonPrompt
{
    public static string? Ask(IWin32Window owner, string title, string label)
    {
        using var f = new Form
        {
            Text = title,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            Width = 420,
            Height = 200
        };

        var tb = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 70 };
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Width = 90 };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Width = 90 };

        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), RowCount = 3, ColumnCount = 1 };
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        panel.Controls.Add(new Label { Text = label, AutoSize = true }, 0, 0);
        panel.Controls.Add(tb, 0, 1);

        var btns = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        btns.Controls.Add(ok);
        btns.Controls.Add(cancel);

        panel.Controls.Add(btns, 0, 2);

        f.Controls.Add(panel);
        f.AcceptButton = ok;
        f.CancelButton = cancel;

        return f.ShowDialog(owner) == DialogResult.OK ? tb.Text.Trim() : null;
    }
}
