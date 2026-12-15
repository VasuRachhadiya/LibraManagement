# Data Flow Map

## End-to-End Data Flows in LibraManagement

```
[User Browser]
   │  (HTTPS via Vercel Edge TLS -> HTTP forwarded to Container :$PORT)
   │  Cookies: __Host-LM-Csrf (HttpOnly, SameSite=Lax), LM.TempData (HttpOnly, SameSite=Lax)
   │  Local Browser Storage only (never sent to server): libramanagement-theme, libramanagement-books-view
   ▼
[Vercel Edge Proxy (iad1)] ──(adds X-Forwarded-For / X-Forwarded-Proto)──▶ [ASP.NET Core 8.0 Kestrel Container]
                                                                               │
                                                                 ┌─────────────┴─────────────┐
                                                                 ▼                           ▼
                                                       [Rate Limiter & Security     [EF Core 8.0.34 / SQLite]
                                                        Headers Middleware]          ├─ Local Dev: ./library.db
                                                                                     └─ Container: /tmp/library.db
                                                                                        Tables: Authors, Books,
                                                                                                Members, Loans
```

## Detailed Input/Output Flows

| Flow | Inputs | Processing | Destination / Storage | External Transmission |
|---|---|---|---|---|
| **Catalog Management** (`BooksController`) | Title, Genre, Year, ISBN, Price, Copies, AuthorId | Server validation (`DataAnnotations`), EF Core LINQ parameterized SQL | `Books` table in SQLite | None |
| **Author Directory** (`AuthorsController`) | Name, Country, Email, Bio | `[Bind]` whitelist, validation, parameterized SQL | `Authors` table in SQLite | None |
| **Member Registration** (`MembersController`) | FullName, Email, Phone, MembershipCode, Tier, JoinedDate, IsActive | `[Bind]` whitelist, email validation, parameterized SQL | `Members` table in SQLite | None |
| **Loan Circulation** (`LoansController`) | BookId, MemberId, LoanDays, Notes | Stock check (`CopiesAvailable > 0`), decrement/increment inventory, overdue fine calculation | `Loans` & `Books` tables in SQLite | None |
| **Catalog CSV Export** (`Books/ExportCsv`) | Optional filter query strings | LINQ query + CSV formula injection sanitization (`Escape`) | Browser file download (`text/csv`) | None |
| **Member JSON Export** (`Members/ExportData/{id}`) | `MemberId` route parameter | EF Core query -> `System.Text.Json` serialization | Browser file download (`application/json`) | None |
| **Health Check** (`/api/health`) | HTTP GET | Aggregate counts (`CountAsync`) | JSON HTTP response | None |
