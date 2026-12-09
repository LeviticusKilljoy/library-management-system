namespace LibraryApp;

public class BorrowForm : Form
{
    private readonly ComboBox cboBook = new() { Left = 30, Top = 50, Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker dtpDue = new() { Left = 30, Top = 110, Width = 340, Format = DateTimePickerFormat.Short };

    public BorrowForm()
    {
        Text = "Library - Borrow a book";
        ClientSize = new Size(400, 220);
        StartPosition = FormStartPosition.CenterParent;

        var lblBook = new Label { Text = "Book", Left = 30, Top = 28, AutoSize = true };
        var lblDue = new Label { Text = "Return by", Left = 30, Top = 88, AutoSize = true };
        var btn = new Button { Text = "Confirm borrow", Left = 30, Top = 155, Width = 340, Height = 36 };

        cboBook.DataSource = DataStore.Books.Where(b => b.Quantity > 0).ToList();
        dtpDue.MinDate = DateTime.Today.AddDays(1);
        dtpDue.Value = DateTime.Today.AddDays(14);

        btn.Click += (_, _) =>
        {
            if (cboBook.SelectedItem is not Book book)
            {
                MessageBox.Show("No books are available.", "Borrow", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            book.Quantity--;
            DataStore.Loans.Add(new Loan { BookTitle = book.Title, BorrowDate = DateTime.Today, DueDate = dtpDue.Value.Date });
            MessageBox.Show($"Borrowed \"{book.Title}\". Due {dtpDue.Value:dd MMM yyyy}.", "Borrowed");
            Close();
        };

        Controls.AddRange(new Control[] { lblBook, cboBook, lblDue, dtpDue, btn });
    }
}
