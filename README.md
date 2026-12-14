# Test Store: Selenium C# automation framework

End-to-end UI tests for a demo online shop ([teststore.automationtesting.co.uk](https://teststore.automationtesting.co.uk/index.php)), built with **Selenium WebDriver**, **C#** and **NUnit**, using the **Page Object Model**. Each run produces two reports: **ExtentReports** (one HTML file) and **Allure** (interactive), with a screenshot attached to every failed test.

## What is tested

| Area | Tests | What they check |
|---|---|---|
| Login | 4 | Home page opens; valid login shows Sign out; wrong password shows "Authentication failed."; empty fields are blocked by the browser |
| Search | 7 | A product name returns only matching products; common terms (Mug, Cushion, Frame) each return a product named after them; nonsense and empty searches show "No matches"; a result opens the right product |
| Navigation | 7 | Top menu lists the 3 categories; each category opens with products and the right breadcrumb; moving between categories; product breadcrumb shows the full path; Home breadcrumb goes back |
| Cart | 9 | New cart is empty; added product appears in the chosen size; two products both appear; remove a line; type quantity 3; type 0 removes the product; minus at 1 removes the product; cart keeps the same contents after navigating; one click adds only that product (known bug, see below) |

Every test has **one expected result**. If the store does something else, the test fails.

Because of BUG-002 the cart can hold items a test did not add. So cart tests find **their own line** by product name and size (`CartPage.FindLine`) and check that line, instead of assuming the cart holds only what the test added.

## Bugs found by this suite

| ID | Bug | Test |
|---|---|---|
| BUG-002 | **Add to cart puts products the visitor did not choose in the cart.** A fresh browser with an empty cart adds one Hummingbird T-shirt in size L, and the cart then also holds the same T-shirt in another size (S or M), sometimes with quantity 2 or 3. One add-to-cart request is sent. Two separate sessions do not see each other's carts, so the extra items come from the add itself. | `AddToCart_OneClick_AddsOnlyThatProduct`, marked `[Ignore]` with the bug ID so the run stays green. Remove the `[Ignore]` line when the bug is fixed. |

## How it is built

- **Page Object Model** (`Pages/`): each page holds its locators and actions. Tests only call page methods and assert.
- **Explicit waits only** (`BasePage`): every wait polls for a condition (element visible, URL changed, AJAX finished). No `Thread.Sleep`, and the implicit wait is off, because mixing the two makes timing unpredictable.
- **Configuration** (`config.json`): base URL, browser, headless mode and wait timeout. Setting the `HEADLESS=true` environment variable overrides the file, for CI.
- **Categories**: `Smoke` for the critical path, `Regression` for the rest.
- **Reports**: `Step("...")` in a test writes the step to the console, Allure and Extent at once. On failure, a screenshot goes to both reports.

```
csharp_store/
├── Config/ConfigReader.cs     # Reads config.json (+ HEADLESS env var)
├── Drivers/DriverManager.cs   # Creates and closes Chrome, one per test
├── Pages/                     # Page objects: BasePage, Home, Login, Search, Category, Product, Cart
├── Tests/                     # BaseTest (setup, teardown, screenshots) + test classes
├── Utils/                     # ExtentReports helpers
└── config.json
```

## Running the tests

Requirements: [.NET SDK 8](https://dotnet.microsoft.com/download) and Google Chrome. Selenium downloads the matching ChromeDriver on its own.

```bash
dotnet test                                   # all tests
dotnet test --filter "TestCategory=Smoke"     # smoke tests only
HEADLESS=true dotnet test                     # without opening a browser window
```

## Reports

**Extent (HTML):** written to `bin/Debug/net8.0/Reports/TestReport_<date>.html`. The path is printed at the end of the run.

**Allure:** raw results go to `allure-results/`. To see the report, install the [Allure command line](https://allurereport.org/docs/install/) and run:

```bash
allure serve allure-results
```

## A note on the demo store

The store is a public practice site shared by many people. It is sometimes down ("The page you are looking for is temporarily unavailable") and other people's activity can change its data. A failure is worth one rerun before it is treated as a bug. For the same reason this repo has no CI workflow: a red build caused by the site being down would say nothing about the tests.

## Author

**Jose Mantecon** · [GitHub](https://github.com/JojoMaL)
