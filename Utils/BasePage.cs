using BetssonChallenge.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Support.UI;

namespace BetssonChallenge.Utils
{
    public abstract class BasePage
    {
        protected AndroidDriver Driver;
        protected abstract By? ErrorMessageLocator { get; }

        public BasePage(AndroidDriver driver)
        {
            Driver = driver;
        }

        private T Retry<T>(Func<T> action, string actionDescription = "action")
        {
            if (!TestConfig.Retry.EnableRetry)
                return action();

            Exception? lastException = null;

            for (int attempt = 1; attempt <= TestConfig.Retry.MaxAttempts; attempt++)
            {
                try
                {
                    return action();
                }
                catch (Exception ex) when (attempt < TestConfig.Retry.MaxAttempts)
                {
                    lastException = ex;
                    Console.WriteLine($"    [Retry {attempt}/{TestConfig.Retry.MaxAttempts}] {actionDescription} failed: {ex.Message}");
                    Thread.Sleep(TestConfig.Retry.Delay);
                }
            }

            throw new Exception(
                $"Failed after {TestConfig.Retry.MaxAttempts} attempts: {actionDescription}",
                lastException);
        }

        private void Retry(Action action, string actionDescription = "action")
        {
            Retry(() =>
            {
                action();
                return true;
            }, actionDescription);
        }

        protected AppiumElement FindElement(By locator, TimeSpan? timeout = null)
        {
            var wait = new WebDriverWait(Driver, timeout ?? TestConfig.Timeouts.DefaultWait);
            return (AppiumElement)wait.Until(d => d.FindElement(locator));
        }

        protected AppiumElement FindElementWithScroll(string uiSelector)
        {
            Console.WriteLine("    -> Using UiScrollable to find element");
            return Driver.FindElement(MobileBy.AndroidUIAutomator(
                $"new UiScrollable(new UiSelector().scrollable(true)).scrollIntoView({uiSelector})"));
        }

        protected void Click(By locator, string message)
        {
            Console.WriteLine($"    -> {message}");
            Retry(() => FindElement(locator).Click(), $"Click({message})");
        }

        protected void ClickWithScroll(string uiSelector, string message)
        {
            Console.WriteLine($"    -> {message}");
            Retry(() => FindElementWithScroll(uiSelector).Click(), $"ClickWithScroll({message})");
        }

        protected void SendKeys(By locator, string text, string message)
        {
            Console.WriteLine($"    -> {message}");
            Retry(() =>
            {
                var element = FindElement(locator);
                element.Clear();
                element.SendKeys(text);
            }, $"SendKeys({message})");
        }

        protected string GetText(By locator, string message)
        {
            Console.WriteLine($"    -> {message}");
            return Retry(() => FindElement(locator).Text, $"GetText({message})");
        }

        protected bool IsElementDisplayed(By locator, string? message = null, TimeSpan? timeout = null)
        {
            try
            {
                var element = FindElement(locator, timeout ?? TestConfig.Timeouts.ShortDelay);
                if (message != null)
                    Console.WriteLine($"    -> {message}");
                return element.Displayed;
            }
            catch
            {
                return false;
            }
        }

        protected bool WaitFor(By locator, Func<IWebElement, bool> condition, TimeSpan? timeout = null)
        {
            try
            {
                var wait = new WebDriverWait(Driver, timeout ?? TestConfig.Timeouts.DefaultWait);
                wait.Until(d =>
                {
                    try
                    {
                        var element = d.FindElement(locator);
                        return element != null && condition(element);
                    }
                    catch (NoSuchElementException) { return false; }
                    catch (StaleElementReferenceException) { return false; }
                });
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public virtual string GetErrorMessage()
        {
            if (ErrorMessageLocator == null)
                return string.Empty;

            try
            {
                return GetText(ErrorMessageLocator, "Getting error message text");
            }
            catch
            {
                return string.Empty;
            }
        }

        public virtual bool IsErrorMessageDisplayed() => !string.IsNullOrEmpty(GetErrorMessage());
    }
}
