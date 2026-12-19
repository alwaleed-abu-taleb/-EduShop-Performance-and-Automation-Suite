# EduShop: Part 3 Playwright for .NET Suite (.NET 8 / C# / MSTest)

## Execution Summary (Per Browser and Suite)

| Suite / Browser | Settings File | Total Tests | Passed | Failed | Flaky | Test Sum | Wall-Clock | HTML Report |
|---|---|---:|---:|---:|---:|---:|---:|---|
| **UI: Chromium** | `chromium.runsettings` (`Workers=1`) | 12 | **12** | 0 | 0 | `34.56 s` | `36.03 s` | `reports/chromium.html` |
| **UI: Firefox** | `firefox.runsettings` (`Workers=1`) | 12 | **12** | 0 | 0 | `41.54 s` | `42.57 s` | `reports/firefox.html` |
| **UI: WebKit** | `webkit.runsettings` (`Workers=1`) | 12 | **12** | 0 | 0 | `69.77 s` | `71.18 s` | `reports/webkit.html` |
| **API and Hybrid** | `chromium.runsettings` (`API\|Hybrid`) | 6 | **6** | 0 | 0 | `11.23 s` | `12.50 s` | `reports/api_and_hybrid.html` |
| **UI: Parallel (Chromium)** | `chromium.parallel.runsettings` (`Workers=4`) | 12 | **12** | 0 | 0 | `64.04 s` | **`25.57 s`** | *(25.3% faster than 34.22 s seq avg)* |
| **UI: 3-Run Stability (Chromium)** | `chromium.runsettings` (3 runs in a row) | 36 | **36** | 0 | **0** | `33.03 s` avg | `34.22 s` avg | Run 1: `35.35 s`, Run 2: `30.23 s`, Run 3: `37.07 s` |

- **Bugs Found (Playwright):** **None (`0` new bugs)**. All 36 cross-browser UI tests, 5 API tests, and 1 Hybrid API+UI test passed. Part 1 bugs (`BUG-01` to `BUG-04`) are tracked in `../docs/Bug_List.xlsx`.
- **Saved Auth Sessions (`PW-R5`):** Customer and admin sessions are saved once at runtime using `StorageStateAsync` (`customerState.json` and `adminState.json` in the test runtime folder) so authenticated tests do not need to log in through the UI every time.
- **Saved Trace Files (`PW-R6`):** `traces/` stores full passing `trace.zip` files (such as `PW_UI_04_PlaceOrderEndToEnd_chromium_PASS_trace.zip` with 65 screenshots, 55 DOM snapshots, and 45 network requests), plus automatic failure screenshots and traces if any test fails.

---

## How to Run the Suite (5 Steps)

1. **Start EduShop with a clean database:** From the EduShop app folder, run:
   ```powershell
   docker-compose.exe down -v
   docker-compose.exe up -d --build
   ```
   Wait until `http://localhost:5000/api/category` and `http://localhost:4200` return HTTP `200`.

2. **Build and install browsers (first time only):** From `playwright/EduShopPlaywrightTests/`, run:
   ```powershell
   dotnet build
   powershell.exe -ExecutionPolicy Bypass -File bin/Debug/net8.0/playwright.ps1 install
   ```

3. **Run the UI tests on Chromium, Firefox, and WebKit:**
   ```powershell
   dotnet test --settings chromium.runsettings --filter "TestCategory=UI" --logger "html;LogFileName=..\reports\chromium.html"
   dotnet test --settings firefox.runsettings  --filter "TestCategory=UI" --logger "html;LogFileName=..\reports\firefox.html"
   dotnet test --settings webkit.runsettings   --filter "TestCategory=UI" --logger "html;LogFileName=..\reports\webkit.html"
   ```

4. **Run the API, Hybrid, and Parallel tests:**
   ```powershell
   dotnet test --settings chromium.runsettings --filter "TestCategory=API|TestCategory=Hybrid" --logger "html;LogFileName=..\reports\api_and_hybrid.html"
   dotnet test --settings chromium.parallel.runsettings --filter "TestCategory=UI"
   ```

5. **Open reports and traces:** View the HTML reports inside `playwright/reports/`, and open any `.zip` trace in `playwright/traces/` with:
   ```powershell
   powershell.exe -ExecutionPolicy Bypass -File bin/Debug/net8.0/playwright.ps1 show-trace ..\traces\PW_UI_04_PlaceOrderEndToEnd_chromium_PASS_trace.zip
   ```
