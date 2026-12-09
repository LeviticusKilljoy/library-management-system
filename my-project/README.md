# Library Management System

<<<<<<< HEAD
Week 3 project: requirements modeling and Windows Forms interface design (C#, .NET 8).
=======

>>>>>>> d2b4e2a1f1d68b05e565198c6e52cab2e35ee1ae

## How to run
1. Install Visual Studio 2022 with the **.NET desktop development** workload.
2. Open `LibraryApp.sln` and press **F5**.
3. Log in with `reader@lib.com` / `123456`.

## Interfaces (`LibraryApp/`)
| Form | File | Purpose |
|---|---|---|
| Log in | `LoginForm.cs` | Email and password login |
| Home | `MainForm.cs` | Loan summary and navigation |
| Search books (feature 1) | `BooksForm.cs` | Search by title or author |
| Borrow a book (feature 2) | `BorrowForm.cs` | Pick a book and return date |

Data is kept in memory (`Models.cs`), so nothing is saved between runs.

## Author
Your Name, Student ID: 00000000

# Diagrams

## Use case diagram
```mermaid
flowchart LR
  R([Reader]) --> UC1(Log in)
  R --> UC2(Search books)
  R --> UC3(Borrow book)
  L([Librarian]) --> UC1
  L --> UC4(Manage books)
  L --> UC5(Manage readers)
  L --> UC6(Process returns)
  UC3 -.include.-> UC1
```

## ERD
```mermaid
erDiagram
  READER ||--o{ LOAN : makes
  BOOK ||--o{ LOAN : "is borrowed in"
  CATEGORY ||--o{ BOOK : groups
  READER { int id PK
    string name
    string email
    string password }
  BOOK { int id PK
    string title
    string author
    int category_id FK
    int quantity }
  CATEGORY { int id PK
    string name }
  LOAN { int id PK
    int reader_id FK
    int book_id FK
    date borrow_date
    date due_date
    date return_date }
```

## Class diagram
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

## Sequence diagram: borrow a book
```mermaid
sequenceDiagram
  actor R as Reader
  participant UI as Borrow screen
  participant S as BookService
  participant DB as Database
  R->>UI: Choose book, click Borrow
  UI->>S: borrow(readerId, bookId)
  S->>DB: Check quantity > 0
  DB-->>S: Available
  S->>DB: Create loan, quantity - 1
  DB-->>S: Saved
  S-->>UI: Loan created
  UI-->>R: Show due date
```
