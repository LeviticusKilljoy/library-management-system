namespace LibraryApp;

public class BooksForm : Form
{
    private readonly TextBox txtSearch = new() { Left = 20, Top = 20, Width = 440 };
    private readonly DataGridView grid = new()
    {
        Left = 20, Top = 60, Width = 540, Height = 260,
        ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public BooksForm()
    {
        Text = "Library - Search books";
        ClientSize = new Size(580, 340);
        StartPosition = FormStartPosition.CenterParent;

        var btn = new Button { Text = "Search", Left = 470, Top = 18, Width = 90 };
        btn.Click += (_, _) => Reload();
        txtSearch.TextChanged += (_, _) => Reload();
        AcceptButton = btn;

        Controls.AddRange(new Control[] { txtSearch, btn, grid });
        Reload();
    }

    private void Reload()
    {
        string q = txtSearch.Text.Trim().ToLower();
        grid.DataSource = DataStore.Books
            .Where(b => b.Title.ToLower().Contains(q) || b.Author.ToLower().Contains(q))
            .Select(b => new { b.Title, b.Author, Available = b.Quantity })
            .ToList();
    }
}
