# EduShop Black Friday Testing: Part 1 (Apache JMeter 5.6.3)

## Execution Summary

**Release Decision:** **NO-GO** (blocked by critical inventory overselling in `BUG-01` and 90-user catalog timeouts in `BUG-02`).

### 1. Tests Run and Key Results
Every test was run against a clean Docker reset (`PostgreSQL 16.16`, `ASP.NET Core 8.0`, `Angular 17 / Nginx`). Setup requests (`SETUP ...`) were filtered out of the HTML dashboards using `-Jjmeter.reportgenerator.sample_filter="^(?!SETUP).*"` (`96/96` setup calls passed on every run).

| Test Suite | Users (Guests / Shoppers / Admins + Oversell) | Duration / Ramp | Filtered Samples | Overall p95 | Max Browse p95 | Checkout p95 | Error % | Throughput | APDEX | Result |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|---|
| **Load + Oversell (`load`)** | **30** (18 / 9 / 3) + **10** Oversell | 300s / 30s | 6,171 | 30.00 ms | 26.95 ms | 161.70 ms | 0.00% | 20.57 /s | 1.000 | **FAIL (`BUG-01` Oversell)** |
| **Stress Step 1 (`stress-030`)** | **30** (18 / 9 / 3) + 0 Oversell | 180s / 30s | 3,846 | 24.65 ms | 22.95 ms | 38.90 ms | 0.00% | 21.38 /s | 1.000 | **PASS** |
| **Stress Step 2 (`stress-060`)** | **60** (36 / 18 / 6) + 0 Oversell | 180s / 30s | 7,038 | 21.00 ms | 20.00 ms | 96.35 ms | 0.00% | 39.12 /s | 1.000 | **PASS (Safe Peak)** |
| **Stress Step 3 (`stress-090`)** | **90** (54 / 27 / 9) + 0 Oversell | 180s / 30s | 5,048 | 4,671.20 ms | **18,695.00 ms** | 39.00 ms | **6.32%** | 27.13 /s | 0.918 | **FAIL (Breaking Point)** |
| **Stress Steps 4-5 (`120`, `150`)** | 120 and 150 users | N/A | N/A | N/A | N/A | N/A | N/A | N/A | N/A | **SKIPPED (`PERF-16` stop rule)** |

- **Oversell Check (`PERF-13`):** Product ID `4` (`4K Smart TV 55"`) was set to `Stock = 5` before the load test. When `10` buyers hit `POST /api/order` at the exact same time (`Synchronizing Timer`), **all `10` orders returned `201 Created`** (`10` units sold), and PostgreSQL `"Products"."Stock"` ended up at **`2`** instead of `0`.

### 2. Bugs Found in Part 1 (`../docs/Bug_List.xlsx`)
| Bug ID | Severity | Type | Summary |
|---|---|---|---|
| **`BUG-01`** | **Critical** | Concurrency | Concurrent `POST /api/order` calls oversell limited stock (`10` units sold when only `5` were available) and leave DB stock at `2` because updates overwrite each other. |
| **`BUG-02`** | **High** | Performance | At 90 users, catalog browse and search endpoints (`GET /api/product`, `GET /api/category`) jump up to `18,695 ms` p95 with `124` socket timeouts (`6.32%` overall errors). |
| **`BUG-03`** | **Medium** | Performance | Admin dashboard (`GET /api/admin/dashboard`) and unpaginated order list (`GET /api/order`) slow down to `1,643-3,620 ms` p95 with 30s timeouts at 90 users. |
| **`BUG-04`** | **Medium** | Validation | `POST /api/cart/items` only checks the quantity in the current request instead of the total quantity already in the user's cart. |

---

## Folder Structure
- `EduShop_Performance.jmx`: Parameterized JMeter 5.6.3 test plan (`setUp`, `Guest`, `Shopper`, `Admin`, `Oversell`).
- `data/`: `customers.csv` (60 users), `oversell_customers.csv` (10 users), `keywords.csv` (12 search terms).
- `results/`: Raw `.jtl` files (`load.jtl`, `stress-030.jtl`, `stress-060.jtl`, `stress-090.jtl`).
- `reports/`: Generated JMeter HTML dashboards (`load/`, `stress-030/`, `stress-060/`, `stress-090/`).

---

## How to Run (5 Steps)

1. **Reset and start EduShop** from the EduShop app folder:
   ```powershell
   docker-compose.exe down -v; docker-compose.exe up -d --build
   ```
2. **Wait for the API** until `http://localhost:5000/api/category` returns HTTP `200`.
3. **Open a terminal in this `jmeter/` folder** and remove old results if you are re-running a test:
   ```powershell
   Remove-Item "results/load.jtl" -Force -ErrorAction SilentlyContinue
   Remove-Item "reports/load" -Recurse -Force -ErrorAction SilentlyContinue
   ```
4. **Run the Load + Oversell test** (30 regular users + 10 oversell users, 300s):
   ```powershell
   jmeter -n -t EduShop_Performance.jmx -Jguests=18 -Jshoppers=9 -Jadmins=3 -Joversell=10 -Jduration=300 -Jrampup=30 -l results/load.jtl -e -o reports/load "-Jjmeter.reportgenerator.sample_filter=^(?!SETUP).*"
   ```
   *(For a Stress step, reset Docker first, set `-Joversell=0`, `-Jduration=180`, and scale the 60/30/10 split. Example for 90 users: `-Jguests=54 -Jshoppers=27 -Jadmins=9 -l results/stress-090.jtl -e -o reports/stress-090`.)*
5. **Check the HTML report and database stock:** Open `reports/load/index.html` in a browser and run:
   ```powershell
   docker exec -i edushop_postgres psql -U postgres -d ecommerce_db -c 'SELECT "Id", "Name", "Stock" FROM "Products" WHERE "Stock" < 100;'
   ```
