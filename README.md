# Library Management System

Week 3 project: requirements modeling and UI design.

## Contents

| Item | File |
|---|---|
| Use case diagram | [docs/usecase.md](docs/usecase.md) |
| ERD | [docs/erd.md](docs/erd.md) |
| Class diagram | [docs/class-diagram.md](docs/class-diagram.md) |
| Sequence diagram | [docs/sequence-diagram.md](docs/sequence-diagram.md) |
| Login screen | [design/login.html](design/login.html) |
| Main screen | [design/main.html](design/main.html) |
| Book search screen | [design/books.html](design/books.html) |
| Borrow screen | [design/borrow.html](design/borrow.html) |
| Lesson 3 exercise | [src/](src/) |

The `.html` screens are meant to be downloaded and opened in a browser.

## 1. Use case diagram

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

## 2. ERD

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

## 3. Class diagram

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

## 4. Sequence diagram: borrow a book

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

## UI design

- Login: [design/login.html](design/login.html)
- Main screen: [design/main.html](design/main.html)
- Feature 1, search books: [design/books.html](design/books.html)
- Feature 2, borrow a book: [design/borrow.html](design/borrow.html)

## Author

Your Name, Student ID: 00000000
