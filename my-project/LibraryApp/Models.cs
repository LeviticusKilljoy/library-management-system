namespace LibraryApp;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int Quantity { get; set; }
    public override string ToString() => Title;
}

public class Loan
{
    public string BookTitle { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
}

// In-memory demo data (no database needed for Week 3)
public static class DataStore
{
    public const string DemoEmail = "reader@lib.com";
    public const string DemoPassword = "123456";

    public static List<Book> Books = new()
    {
        new Book { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", Quantity = 3 },
        new Book { Id = 2, Title = "Database Systems", Author = "Ramez Elmasri", Quantity = 0 },
        new Book { Id = 3, Title = "Design Patterns", Author = "Erich Gamma", Quantity = 2 },
        new Book { Id = 4, Title = "Introduction to Algorithms", Author = "Thomas Cormen", Quantity = 1 },
    };

    public static List<Loan> Loans = new();

    public static bool Login(string email, string password) =>
        email == DemoEmail && password == DemoPassword;
}
