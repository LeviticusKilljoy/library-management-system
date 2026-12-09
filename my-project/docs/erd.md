# ERD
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
