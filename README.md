# EduShop Performance & Automation QA Suite

End-to-end QA project evaluating Black Friday readiness for **EduShop** (Angular 17, ASP.NET Core 8.0 API, PostgreSQL 16, JWT Auth, Docker Compose) across three testing pillars:

1. **Performance & Concurrency Testing** with **Apache JMeter 5.6.3**
2. **UI Automation** with **Selenium WebDriver (.NET 8, C#, MSTest)**
3. **Cross-Browser UI, API, Hybrid & Parallel Automation** with **Playwright for .NET (.NET 8, C#, MSTest)**

> **Release Decision (Performance):** **NO-GO** due to a critical inventory overselling race condition (`BUG-01`) and 90-user catalog search timeouts (`BUG-02`).

---

## Quick Results Summary

| Part | Tool / Stack | Scope | Result | Key Highlights |
|---|---|---|---|---|
| **Part 1** | Apache JMeter 5.6.3 | Load (30+10 Oversell) & Stress (30/60/90 users) | **NO-GO** | Safe peak at **60 users** (`0.00%` errors, `21.00 ms` p95); breaks at **90 users** (`6.32%` errors, `18,695 ms` max browse p95); overselling confirmed (**10 orders sold from 5 stock**, DB stock left at `2`) |
| **Part 2** | Selenium WebDriver (.NET 8) | 13 UI scenarios (24 test cases, Excel DDT) | **24 / 24 Passed** | 2 consecutive clean-DB runs, **0 flaky**, POM structure, explicit waits only (`0` `Thread.Sleep`), ExtentReports HTML output |
| **Part 3** | Playwright for .NET (.NET 8) | 5 shared UI scenarios (×3 browsers), 5 API, 1 Hybrid | **42 / 42 Passed** | Chromium `12/12`, Firefox `12/12`, WebKit `12/12`, API & Hybrid `6/6`; **0 flaky** across 3 Chromium runs; **25.3% faster** with `Workers=4` |

---

## Repository Structure

```text
├── docs/
│   ├── Bug_List.xlsx                # Consolidated defect log (BUG-01 to BUG-04) with Summary formulas
│   ├── Performance_Findings.pdf     # 3-page JMeter Load, Stress, Oversell & Go/No-Go report
│   └── Selenium_vs_Playwright.pdf   # 2-page comparison report with real code & measured metrics
├── jmeter/
│   ├── EduShop_Performance.jmx      # Parameterized JMeter 5.6.3 test plan
│   ├── data/                        # customers.csv (60), oversell_customers.csv (10), keywords.csv (12)
│   ├── results/                     # Raw .jtl files (load, stress-030, stress-060, stress-090)
│   ├── reports/                     # Generated JMeter HTML dashboards
│   └── README.md                    # Execution summary & 5-step run guide
├── selenium/
│   ├── EduShopSeleniumTests/        # .NET 8 MSTest solution (AssistantMethods, Data, Helpers, POM, TestMethods)
│   ├── TestData/EduShopTestData.xlsx # Data-driven Excel sheets (SEL-01, SEL-03, SEL-06, SEL-09)
│   ├── reports/ExtentReport.html    # Full ExtentReports HTML output (24/24 Passed)
│   └── README.md                    # Execution summary & 5-step run guide
├── playwright/
│   ├── EduShopPlaywrightTests/      # .NET 8 MSTest solution + chromium/firefox/webkit/parallel .runsettings
│   ├── reports/                     # HTML reports per browser + API & Hybrid
│   ├── traces/                      # 10 retained Playwright trace .zip archives
│   └── README.md                    # Execution summary & 5-step run guide
└── صور التجربة/                     # Evidence screenshots from JMeter, Selenium, and Playwright runs
```

---

## Part 1: Performance Testing (JMeter)

All runs executed via CLI against a freshly reset Docker stack with `SETUP` samplers excluded from HTML reports via `-Jjmeter.reportgenerator.sample_filter="^(?!SETUP).*"`.

| Run | Users (G / S / A + Oversell) | Samples | Overall p95 | Max Browse p95 | Checkout p95 | Error % | Throughput | APDEX | Status |
|---|---|---:|---:|---:|---:|---:|---:|---:|---|
| **Load + Oversell** | 30 (18 / 9 / 3) + 10 | 6,171 | 30.00 ms | 26.95 ms | 161.70 ms | 0.00% | 20.57 /s | 1.000 | **Fail (`BUG-01`)** |
| **Stress 30** | 30 (18 / 9 / 3) | 3,846 | 24.65 ms | 22.95 ms | 38.90 ms | 0.00% | 21.38 /s | 1.000 | **Pass** |
| **Stress 60** | 60 (36 / 18 / 6) | 7,038 | 21.00 ms | 20.00 ms | 96.35 ms | 0.00% | 39.12 /s | 1.000 | **Pass (Safe Peak)** |
| **Stress 90** | 90 (54 / 27 / 9) | 5,048 | 4,671.20 ms | **18,695.00 ms** | 39.00 ms | **6.32%** | 27.13 /s | 0.918 | **Fail (Breaking Point)** |

### Defects Logged (`docs/Bug_List.xlsx`)

| ID | Severity | Type | Summary |
|---|---|---|---|
| **BUG-01** | Critical | Concurrency | Concurrent `POST /api/order` oversells limited stock (10 orders created from 5 stock) and leaves DB stock at `2` due to lost updates. |
| **BUG-02** | High | Performance | Catalog browse/search spikes to `18,695 ms` p95 with `124` socket timeouts (`6.32%` errors) at 90 concurrent users. |
| **BUG-03** | Medium | Performance | Admin dashboard and unpaginated orders slow to `1,643-3,620 ms` p95 with 30s timeouts at 90 users. |
| **BUG-04** | Medium | Validation | `POST /api/cart/items` checks only the current request quantity instead of cumulative cart quantity against stock. |

---

## Parts 2 & 3: Selenium vs. Playwright (Measured Comparison)

Full analysis and verbatim code snippets are in [`docs/Selenium_vs_Playwright.pdf`](docs/Selenium_vs_Playwright.pdf).

| Metric (5 Shared Scenarios) | Selenium WebDriver | Playwright for .NET |
|---|---|---|
| **Supporting Page Objects LOC** | 495 physical / 414 SLOC (10 files) | **231 physical / 179 SLOC** (8 files, **-53.3%**) |
| **Full Project LOC** | 1,642 physical / 1,390 SLOC (UI only) | **1,062 physical / 879 SLOC** (UI + API + Hybrid) |
| **Sequential Runtime (Avg)** | 31.40 s | 33.03 s test sum / 34.22 s wall (best 30.23 s) |
| **Authenticated E2E (`SEL-08` / `PW_UI_04`)** | 8.78 s (UI login) | **3.48 s** (`StorageState`, **2.52x faster**) |
| **RBAC Redirect (`SEL-13` / `PW_UI_05`)** | 6.36 s (UI login) | **1.88 s** (`StorageState`, **3.38x faster**) |
| **Parallel Execution (`Workers=4`)** | Sequential only | **25.57 s** (**25.3% faster**) |
| **Stability** | 24/24 × 2 runs (**0 flaky**) | 12/12 × 3 runs + 36/36 cross-browser (**0 flaky**) |
| **Fixed Waits (`Thread.Sleep` / `WaitForTimeout`)** | **0** | **0** |
| **Cross-Browser Config** | Driver & options setup per browser | One-line `.runsettings` switch (Chromium, Firefox, WebKit) |

**Recommendation:** Adopt **Playwright for .NET** for new EduShop automation due to lower Page Object maintenance, built-in auto-waiting, native `APIRequestContext` for API/Hybrid testing, interactive `trace.zip` debugging, and Windows cross-browser support.

---

## Visual Evidence

| JMeter Stress (90 Users Breaking Point) | Selenium ExtentReport (24/24 Passed) |
| :---: | :---: |
| ![JMeter Stress 90 Chart](صور%20التجربة/07_JMeter_Stress090_Threads_vs_ResponseTime.png) | ![Selenium ExtentReport](صور%20التجربة/03_Selenium_ExtentReport_24of24_Passed.png) |

| Playwright Chromium UI (12/12 Passed) | Playwright API & Hybrid (6/6 Passed) |
| :---: | :---: |
| ![Playwright Chromium Report](صور%20التجربة/04_Playwright_Chromium_12of12_Passed.png) | ![Playwright API and Hybrid Report](صور%20التجربة/05_Playwright_API_Hybrid_6of6_Passed.png) |

---

## How to Run

Make sure **EduShop** is running locally (`http://localhost:4200` and `http://localhost:5000`) via `docker-compose up -d --build`. See each module's guide for exact commands:

- **JMeter:** [`jmeter/README.md`](jmeter/README.md)
- **Selenium:** [`selenium/README.md`](selenium/README.md) (`dotnet test` from `selenium/EduShopSeleniumTests/`)
- **Playwright:** [`playwright/README.md`](playwright/README.md) (`dotnet test --settings chromium.runsettings` from `playwright/EduShopPlaywrightTests/`)

> Note: Both C# solutions resolve data and report paths dynamically using relative paths (`AppContext.BaseDirectory`), with zero hardcoded machine paths.
