# Use case diagram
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
