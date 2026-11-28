# Library System (ASP.NET Core Web API)

Books / Authors / Borrowers / Loans.

| Relationship | Mapping |
|---|---|
| Author -> Books | One-to-Many |
| Book <-> Borrower | Many-to-Many through `Loan` (BookId, BorrowerId, LoanDate, ReturnDate) |

## Run with Docker
```bash
docker compose up --build
# Swagger: http://localhost:8080/swagger
```

## Run locally
Set `ConnectionStrings` in `LibrarySystem/appsettings.json`, then:
```bash
dotnet run --project LibrarySystem
dotnet test
```
Flow: `POST /api/account/register` -> `POST /api/account/login` -> use the token in Swagger's **Authorize** button.
