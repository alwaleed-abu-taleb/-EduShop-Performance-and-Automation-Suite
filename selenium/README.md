# EduShop: Part 2 Selenium WebDriver Suite (.NET 8 / C# / MSTest)

## Execution Summary

| Metric | Value |
|---|---|
| **Stack** | .NET 8, C#, MSTest 3.1.1, Selenium WebDriver 4.54.0, ExtentReports 5.0.4, ClosedXML 0.105.1 |
| **Browser** | Google Chrome 158.0.8127.108 (managed by Selenium Manager) |
| **Scenarios Covered** | 13 (`SEL-01` to `SEL-13`, with 4 Excel data-driven tests) |
| **Total Test Cases Run** | **24** per run |
| **Passed** | **24 / 24 (100%)** |
| **Failed** | **0** |
| **Stability Check (2 Clean-DB Runs)** | **Run 1:** 24/24 Passed (`144.28 s` wall / `111.54 s` test sum)<br>**Run 2:** 24/24 Passed (`105.24 s` wall / `94.15 s` test sum)<br>**Flaky Tests:** `0` |
| **Bugs Found (Selenium)** | **None** (`0` UI functional bugs found by `SEL-01` to `SEL-13`; Part 1 bugs `BUG-01` to `BUG-04` are in `../docs/Bug_List.xlsx`) |
| **HTML Report** | `reports/ExtentReport.html` (saved from clean Run 2) |

### 5 Shared Scenarios: Runtime and LOC Baseline (Used for Part 3 Comparison)

| Scenario | Test Method | Rows | Run 1 (s) | Run 2 (s) | Avg (s) | Lines (Total / SLOC) |
|---|---|---:|---:|---:|---:|---:|
| **SEL-01** Login (Data-Driven) | `SEL01_LoginDataDriven` (+ `GetLoginData`) | 5 | 10.92 | 11.67 | 11.29 | 40 / 38 |
| **SEL-03** Search (Data-Driven) | `SEL03_SearchByKeyword` (+ `GetSearchData`) | 4 | 2.62 | 3.05 | 2.83 | 31 / 29 |
| **SEL-07** Add to Wishlist | `SEL07_AddToWishlist` | 1 | 2.14 | 2.14 | 2.14 | 20 / 18 |
| **SEL-08** Place Order E2E | `SEL08_PlaceOrderEndToEnd` | 1 | 8.95 | 8.61 | 8.78 | 39 / 32 |
| **SEL-13** RBAC Admin Access | `SEL13_CustomerDeniedAdminAccess` | 1 | 6.25 | 6.47 | 6.36 | 15 / 13 |
| **Subtotal (5 Shared Tests)** | Total | **12** | **30.87** | **31.93** | **31.40** | **145 / 130** |
| **Supporting Page Objects (10 files)** | `LoginPage`, `NavBar`, `HomePage`, `ProductListPage`, `ProductDetailsPage`, `WishlistPage`, `CartPage`, `CheckoutPage`, `OrdersPage`, `AdminDashboardPage` | N/A | N/A | N/A | N/A | **495 / 414** |
| **Full Selenium Project (30 `.cs` files)** | All Pages, Core helpers, Models, and Tests | **24** | **111.54** (test) / **144.28** (wall) | **94.15** (test) / **105.24** (wall) | **102.85** (test) / **124.76** (wall) | **1,642 / 1,390** |

---

## How to Run the Suite (5 Steps)

1. **Check Prerequisites:** Make sure **.NET 8 SDK**, **Google Chrome**, and **Docker Desktop** are installed and running.
2. **Start EduShop with a clean database:** From the EduShop app folder, run:
   ```powershell
   docker-compose.exe down -v
   docker-compose.exe up -d --build
   ```
3. **Wait for the app to load:** Check that `http://localhost:5000/api/category` and `http://localhost:4200` both return HTTP `200`.
4. **Run the Selenium tests:** From `selenium/EduShopSeleniumTests/`, run:
   ```powershell
   dotnet test --nologo --logger "console;verbosity=normal"
   ```
5. **View the report:** Open `selenium/reports/ExtentReport.html` in a browser to check pass/fail results, runtimes, and any failure screenshots.
