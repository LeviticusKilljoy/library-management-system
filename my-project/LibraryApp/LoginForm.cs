namespace LibraryApp;

public class LoginForm : Form
{
    private readonly TextBox txtEmail = new() { Left = 30, Top = 70, Width = 280 };
    private readonly TextBox txtPassword = new() { Left = 30, Top = 125, Width = 280, UseSystemPasswordChar = true };

    public LoginForm()
    {
        Text = "Library - Log in";
        ClientSize = new Size(340, 260);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var title = new Label { Text = "Log in", Left = 30, Top = 15, AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold) };
        var lblEmail = new Label { Text = "Email", Left = 30, Top = 50, AutoSize = true };
        var lblPass = new Label { Text = "Password", Left = 30, Top = 105, AutoSize = true };
        var btn = new Button { Text = "Log in", Left = 30, Top = 175, Width = 280, Height = 36 };
        var hint = new Label { Text = $"Demo: {DataStore.DemoEmail} / {DataStore.DemoPassword}", Left = 30, Top = 225, AutoSize = true, ForeColor = Color.Gray };

        btn.Click += (_, _) =>
        {
            if (DataStore.Login(txtEmail.Text.Trim(), txtPassword.Text))
                DialogResult = DialogResult.OK;
            else
                MessageBox.Show("Wrong email or password.", "Log in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        };
        AcceptButton = btn;
        Controls.AddRange(new Control[] { title, lblEmail, txtEmail, lblPass, txtPassword, btn, hint });
    }
}
