using BetssonChallenge.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace BetssonChallenge.Pages
{
    public class CheckoutPage : BasePage
    {
        private static class Locators
        {
            public static readonly By CheckoutContainer = MobileBy.AccessibilityId("test-Checkout: Your Info");
            public static readonly By CheckoutOverviewContainer = MobileBy.AndroidUIAutomator("new UiSelector().text(\"CHECKOUT: OVERVIEW\")");
            public static readonly By FirstNameInput = MobileBy.AccessibilityId("test-First Name");
            public static readonly By LastNameInput = MobileBy.AccessibilityId("test-Last Name");
            public static readonly By ZipCodeInput = MobileBy.AccessibilityId("test-Zip/Postal Code");
            public static readonly By ContinueButton = MobileBy.AccessibilityId("test-CONTINUE");
            public static readonly By ErrorMessage = MobileBy.AndroidUIAutomator("new UiSelector().textContains(\"is required\")");
            public static readonly By FirstNameErrorMessage = MobileBy.AndroidUIAutomator("new UiSelector().text(\"First Name is required\")");
            public static readonly By LastNameErrorMessage = MobileBy.AndroidUIAutomator("new UiSelector().text(\"Last Name is required\")");
            public static readonly By PostalCodeErrorMessage = MobileBy.AndroidUIAutomator("new UiSelector().text(\"Postal Code is required\")");

            public const string CancelButton = "new UiSelector().text(\"CANCEL\")";
            public const string FinishButton = "new UiSelector().text(\"FINISH\")";
            public const string ConfirmationMessage = "new UiSelector().text(\"CHECKOUT: COMPLETE!\")";
        }

        protected override By ErrorMessageLocator => Locators.ErrorMessage;

        public CheckoutPage(AndroidDriver driver) : base(driver)
        {
        }

        public bool IsCheckoutPageDisplayed()
        {
            return IsElementDisplayed(Locators.CheckoutContainer, "Verifying checkout page is displayed");
        }

        public bool IsCheckoutOverviewPageDisplayed()
        {
            return IsElementDisplayed(Locators.CheckoutOverviewContainer, "Verifying checkout overview page is displayed");
        }

        public void EnterFirstName(string firstName)
        {
            SendKeys(Locators.FirstNameInput, firstName, $"Entering first name: {firstName}");
        }

        public void EnterLastName(string lastName)
        {
            SendKeys(Locators.LastNameInput, lastName, $"Entering last name: {lastName}");
        }

        public void EnterZipCode(string zipCode)
        {
            SendKeys(Locators.ZipCodeInput, zipCode, $"Entering zip code: {zipCode}");
        }

        public void ClickContinueButton()
        {
            Click(Locators.ContinueButton, "Clicking continue button");
        }

        public void ClickContinueButtonAndWaitForOverview()
        {
            Click(Locators.ContinueButton, "Clicking continue button");
            WaitFor(Locators.CheckoutOverviewContainer, e => e.Displayed, TimeSpan.FromSeconds(5));
        }

        public void ClickCancelButton()
        {
            ClickWithScroll(Locators.CancelButton, "Clicking cancel button");
        }

        public void ClickFinishButton()
        {
            ClickWithScroll(Locators.FinishButton, "Clicking finish button");
        }

        public bool IsOrderConfirmationDisplayed()
        {
            try
            {
                FindElementWithScroll(Locators.ConfirmationMessage);
                Console.WriteLine("    -> Verifying order confirmation is displayed");
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool IsFirstNameErrorDisplayed()
        {
            return IsElementDisplayed(Locators.FirstNameErrorMessage, "Verifying First Name error is displayed");
        }

        public bool IsLastNameErrorDisplayed()
        {
            return IsElementDisplayed(Locators.LastNameErrorMessage, "Verifying Last Name error is displayed");
        }

        public bool IsPostalCodeErrorDisplayed()
        {
            return IsElementDisplayed(Locators.PostalCodeErrorMessage, "Verifying Postal Code error is displayed");
        }
    }
}
