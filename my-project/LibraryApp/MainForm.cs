namespace LibraryApp;

public class MainForm : Form
{
    public bool LoggedOut { get; private set; }
    private readonly Label lblSummary = new() { Left = 30, Top = 70, AutoSize = true };

    public MainForm()
    {
        Text = "Library - Home";
        ClientSize = new Size(420, 280);
        StartPosition = FormStartPosition.CenterScreen;

        var title = new Label { Text = "Welcome back", Left = 30, Top = 15, AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold) };
        var btnSearch = new Button { Text = "Search books", Left = 30, Top = 110, Width = 360, Height = 36 };
        var btnBorrow = new Button { Text = "Borrow a book", Left = 30, Top = 155, Width = 360, Height = 36 };
        var btnLogout = new Button { Text = "Log out", Left = 30, Top = 215, Width = 360, Height = 36 };

        btnSearch.Click += (_, _) => { using var f = new BooksForm(); f.ShowDialog(this); };
        btnBorrow.Click += (_, _) => { using var f = new BorrowForm(); f.ShowDialog(this); RefreshSummary(); };
        btnLogout.Click += (_, _) => { LoggedOut = true; Close(); };

        Controls.AddRange(new Control[] { title, lblSummary, btnSearch, btnBorrow, btnLogout });
        RefreshSummary();
    }

    private void RefreshSummary()
    {
        int n = DataStore.Loans.Count;
        lblSummary.Text = n == 0
            ? "You have no books on loan."
            : $"Books on loan: {n}. Next due: {DataStore.Loans.Min(l => l.DueDate):dd MMM yyyy}";
    }
}
