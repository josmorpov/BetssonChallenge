# BetssonChallenge - Mobile Test Automation

Android test automation for Sauce Labs demo app using Appium, SpecFlow and .NET 7.

## Project Structure

```
BetssonChallenge/
├── Config/
│   ├── TestConfig.cs          # Appium, timeouts and retry configuration
│   └── TestData.cs            # Test users and checkout data
├── Drivers/
│   └── AppiumDriverManager.cs # Driver lifecycle management
├── Features/
│   ├── Login.feature          # Login scenarios
│   ├── Checkout.feature       # Cart and checkout scenarios
│   └── Navigation.feature     # Navigation and sorting scenarios
├── Hooks/
│   └── Hooks.cs               # SpecFlow hooks and reporting
├── Pages/
│   ├── LoginPage.cs
│   ├── ProductsPage.cs
│   ├── CartPage.cs
│   └── CheckoutPage.cs
├── Steps/
│   ├── LoginSteps.cs
│   ├── CheckoutSteps.cs
│   └── NavigationSteps.cs
├── Utils/
│   ├── BasePage.cs            # Base class for all pages
│   └── StepDefinitions.cs     # Base class for all steps
└── app/
    └── Android.SauceLabs.Mobile.Sample.app.2.7.1.apk
```

## Environment Setup

### Requirements

- .NET 7 SDK
- Node.js (v16+)
- Appium
- Android Studio
- JDK 11+
- LivingDoc CLI
- Sauce Labs demo app v2.7.1

### Installation

**1. Install .NET 7**
```bash
# Download from https://dotnet.microsoft.com/download/dotnet/7.0
```

**2. Install Appium**
```bash
npm install -g appium
```

**3. Install LivingDoc CLI**
```bash
dotnet tool install --global SpecFlow.Plus.LivingDoc.CLI
```

**4. Install Android Studio**
- Download from https://developer.android.com/studio
- Install Android SDK (API 28+)
- Configure ANDROID_HOME and ANDROID_SDK_ROOT environment variables

**5. Install JDK**
```bash
# Download from https://adoptium.net/
```

## Running Tests

### 1. Start Appium
```bash
appium
```

### 2. Start Android Emulator

From Android Studio Device Manager. I use a Pixel 5 emulator


Verify connection:
```bash
adb devices
```

### 3. Install the App
```bash
adb install -r app/Android.SauceLabs.Mobile.Sample.app.2.7.1.apk
```

### 4. Run Tests
```bash
# All tests
dotnet test

# By category
dotnet test --filter "Category=login"
dotnet test --filter "Category=checkout"
dotnet test --filter "Category=navigation"
```

### 5. Generate Report
```bash
livingdoc test-assembly bin\Debug\net7.0\BetssonChallenge.dll -t bin\Debug\net7.0\TestExecution.json --output LivingDoc.html
start LivingDoc.html
```

## Retry Configuration

The framework includes automatic retry for flaky actions. Configure in `Config/TestConfig.cs`:

**What gets retried:**
- FindElement
- Click
- SendKeys
- GetText

## Docker Support

### Run with Docker Compose
```bash
docker-compose up --build
```

This starts:
- Appium server
- Android emulator
- Test runner

Reports are saved to `./reports/LivingDoc.html`

## Known Limitations

- Sequential test execution only
- Android only (no iOS)
- Sauce Labs demo app v2.7.1 only
- There are too many tests to implement. This is only an example
- Text-based selectors for scroll: Elements that require scrolling (FINISH, CANCEL, CHECKOUT, REMOVE buttons) use `UiSelector().text("...")` strings. If the button text changes in the app, the tests will fail and the selector strings need to be updated in the corresponding Page classes

