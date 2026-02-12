using BetssonChallenge.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace BetssonChallenge.Pages
{
    public class LoginPage : BasePage
    {
        private static class Locators
        {
            public static readonly By UsernameInput = MobileBy.AccessibilityId("test-Username");
            public static readonly By PasswordInput = MobileBy.AccessibilityId("test-Password");
            public static readonly By LoginButton = MobileBy.AccessibilityId("test-LOGIN");
            
            public static By GetErrorMessageLocator(string errorText) =>
                By.XPath($"//android.widget.TextView[@text=\"{errorText}\"]");
        }

        private string _expectedErrorMessage = string.Empty;

        protected override By? ErrorMessageLocator => 
            string.IsNullOrEmpty(_expectedErrorMessage) ? null : Locators.GetErrorMessageLocator(_expectedErrorMessage);

        public LoginPage(AndroidDriver driver) : base(driver)
        {
        }

        public void EnterUsername(string username)
        {
            SendKeys(Locators.UsernameInput, username, $"Entering username: {username}");
        }

        public void EnterPassword(string password)
        {
            SendKeys(Locators.PasswordInput, password, "Entering password");
        }

        public void ClickLoginButton()
        {
            Click(Locators.LoginButton, "Clicking login button");
        }

        public bool IsLoginPageDisplayed()
        {
            return IsElementDisplayed(Locators.UsernameInput, "Verifying login page is displayed");
        }

        public void SetExpectedErrorMessage(string errorMessage)
        {
            _expectedErrorMessage = errorMessage;
        }
    }
}
