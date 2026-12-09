# Sequence diagram: borrow a book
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
