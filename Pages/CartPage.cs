using BetssonChallenge.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace BetssonChallenge.Pages
{
    public class CartPage : BasePage
    {
        private static class Locators
        {
            public static readonly By ContinueShoppingButton = MobileBy.AccessibilityId("test-CONTINUE SHOPPING");
            public static readonly By EmptyCartMessage = MobileBy.AndroidUIAutomator("new UiSelector().text(\"No Items\")");

            public const string CheckoutButton = "new UiSelector().text(\"CHECKOUT\")";
            public const string RemoveButton = "new UiSelector().text(\"REMOVE\")";
            public static string ProductInCart(string productName) => $"new UiSelector().text(\"{productName}\")";
        }

        protected override By? ErrorMessageLocator => null;

        public CartPage(AndroidDriver driver) : base(driver)
        {
        }

        public bool IsCartPageDisplayed()
        {
            return IsElementDisplayed(Locators.ContinueShoppingButton, "Verifying cart page is displayed");
        }

        public void ClickContinueShoppingButton()
        {
            Click(Locators.ContinueShoppingButton, "Clicking continue shopping button");
        }

        public void ClickCheckoutButton()
        {
            ClickWithScroll(Locators.CheckoutButton, "Clicking checkout button");
        }

        public bool IsCartEmpty()
        {
            return IsElementDisplayed(Locators.EmptyCartMessage, "Verifying cart is empty");
        }

        public void RemoveProductFromCart(string productName)
        {
            FindElementWithScroll(Locators.ProductInCart(productName));
            ClickWithScroll(Locators.RemoveButton, $"Removing product from cart: {productName}");
        }

        public bool IsProductInCart(string productName)
        {
            try
            {
                FindElementWithScroll(Locators.ProductInCart(productName));
                Console.WriteLine($"    -> Verifying product in cart: {productName}");
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
