## Warehouse Management System – Technical Report

### Team & Responsibilities
- **Student A – Architecture & Storage**: Planned folder structure, defined models/interfaces, and implemented file persistence helpers.
- **Student B – Business Logic & Services**: Implemented user, category, product, cart, order, and report services with validation and exception handling.
- **Student C – UI & Testing**: Built the console menus, POS workflow, and verified scenarios end-to-end.

### Data Structures
- **Lists of domain objects** (`List<User>`, `List<Category>`, etc.) are loaded from the corresponding `.txt` files because they offer straightforward indexing, filtering, and updates for a file-backed project without requiring databases.
- **Struct `OrderItem`** keeps each invoice line lightweight and value-like, ideal for cart calculations.
- **`Cart` aggregate** wraps a private `List<OrderItem>` and exposes read-only collections to keep the shopping cart consistent before checkout.
- **StringBuilder-based reports** accumulate multiline invoice and monthly summaries efficiently without repeated string allocations.

### Main Classes & Key Methods
- `UserService.Login`, `CreateUser`, `EnsureDefaultAdmin`: hash-based authentication plus admin bootstrap.
- `CategoryService` / `ProductService`: CRUD operations with regex validation, duplication checks, and stock adjustments stored in text files.
- `CartService` (sealed) and `Cart`: manage POS cart state, quantities, and totals while enforcing SRP.
- `OrderService.CreateOrder`: converts the cart into a persisted order, decrements stock, and serializes items.
- `ReportService.BuildMonthlyReport` / `BuildInvoice`: produce the requested reports and invoices with totals and profit figures.
- `ConsoleMenu.Run`: orchestrates authentication, admin tools, POS flow, and reporting without mixing UI with business logic.

