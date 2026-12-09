# Class diagram
```mermaid
classDiagram
  class User { +int id
    +string name
    +string email
    +login() bool }
  class Reader { +searchBook() List
    +borrowBook(Book) Loan }
  class Librarian { +addBook(Book)
    +removeBook(int id)
    +processReturn(Loan) }
  class Book { +int id
    +string title
    +string author
    +int quantity
    +isAvailable() bool }
  class Loan { +date borrowDate
    +date dueDate
    +date returnDate
    +isOverdue() bool }
  User <|-- Reader
  User <|-- Librarian
  Reader "1" --> "*" Loan
  Loan "*" --> "1" Book
```
