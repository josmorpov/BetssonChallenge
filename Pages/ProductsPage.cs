using BetssonChallenge.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace BetssonChallenge.Pages
{
    public class ProductsPage : BasePage
    {
        private static class Locators
        {
            public static readonly By ProductsContainer = MobileBy.AccessibilityId("test-PRODUCTS");
            public static readonly By CartButton = MobileBy.AccessibilityId("test-Cart");
            public static readonly By FilterButton = MobileBy.AccessibilityId("test-Modal Selector Button");
            public static readonly By AddToCartButton = MobileBy.AccessibilityId("test-ADD TO CART");
            public static readonly By ProductNames = MobileBy.AccessibilityId("test-Item title");
            public static readonly By ProductPrices = MobileBy.AccessibilityId("test-Price");
            public static readonly By ProductItem = MobileBy.AccessibilityId("test-Item");

            public static By SortOption(string option) => MobileBy.AndroidUIAutomator($"new UiSelector().text(\"{option}\")");
            public static string Product(string productName) => $"new UiSelector().text(\"{productName}\")";
        }

        protected override By? ErrorMessageLocator => null;

        public ProductsPage(AndroidDriver driver) : base(driver)
        {
        }

        public bool IsProductsPageDisplayed()
        {
            return IsElementDisplayed(Locators.ProductsContainer, "Verifying products page is displayed");
        }

        public void ClickCartIcon()
        {
            Click(Locators.CartButton, "Clicking cart icon");
        }

        public void ClickFilterButton()
        {
            Click(Locators.FilterButton, "Clicking filter button");
        }

        public void SelectSortOption(string option)
        {
            Click(Locators.SortOption(option), $"Selecting sort option: {option}");
        }

        public void AddProductToCart(string productName)
        {
            FindElementWithScroll(Locators.Product(productName));
            Click(Locators.AddToCartButton, $"Adding product to cart: {productName}");
        }

        public void AddFirstAvailableProductToCart()
        {
            Click(Locators.AddToCartButton, "Adding first available product to cart");
        }

        public int GetCartItemCount()
        {
            try
            {
                Console.WriteLine("    -> Getting cart item count");
                var cartElement = Driver.FindElement(Locators.CartButton);
                var textElements = cartElement.FindElements(By.ClassName("android.widget.TextView"));
                
                foreach (var element in textElements)
                {
                    string text = element.Text?.Trim() ?? "";
                    if (!string.IsNullOrEmpty(text) && int.TryParse(text, out int count))
                    {
                        Console.WriteLine($"    -> Cart contains {count} item(s)");
                        return count;
                    }
                }
                
                Console.WriteLine("    -> No cart count found - cart is empty");
                return 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public int GetProductCount()
        {
            try
            {
                var products = Driver.FindElements(Locators.ProductItem);
                return products.Count;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public List<string> GetProductNames()
        {
            try
            {
                Console.WriteLine("    -> Getting all product names");
                var elements = Driver.FindElements(Locators.ProductNames);
                return elements.Select(e => e.Text).ToList();
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }

        public List<decimal> GetProductPrices()
        {
            try
            {
                Console.WriteLine("    -> Getting all product prices");
                var elements = Driver.FindElements(Locators.ProductPrices);
                var prices = new List<decimal>();
                
                foreach (var element in elements)
                {
                    string priceText = element.Text.Replace("$", "").Trim();
                    if (decimal.TryParse(priceText, out decimal price))
                    {
                        prices.Add(price);
                    }
                }
                
                return prices;
            }
            catch (Exception)
            {
                return new List<decimal>();
            }
        }

        public bool AreProductsSortedAlphabetically(bool ascending = true)
        {
            var productNames = GetProductNames();
            
            if (productNames.Count < 2)
                return true;

            var sortedNames = ascending 
                ? productNames.OrderBy(n => n).ToList() 
                : productNames.OrderByDescending(n => n).ToList();

            return productNames.SequenceEqual(sortedNames);
        }

        public bool AreProductsSortedByPrice(bool ascending = true)
        {
            var productPrices = GetProductPrices();
            
            if (productPrices.Count < 2)
                return true;

            var sortedPrices = ascending 
                ? productPrices.OrderBy(p => p).ToList() 
                : productPrices.OrderByDescending(p => p).ToList();

            return productPrices.SequenceEqual(sortedPrices);
        }

        public string GetFirstAvailableProductName()
        {
            var productNames = GetProductNames();
            if (productNames.Count == 0)
                throw new Exception("No products available on the page");
            
            Console.WriteLine($"    -> Getting first available product: {productNames[0]}");
            return productNames[0];
        }

        public string GetProductNameAtIndex(int index)
        {
            var productNames = GetProductNames();
            if (index >= productNames.Count)
                throw new Exception($"Product at index {index} not found. Only {productNames.Count} products available.");
            
            Console.WriteLine($"    -> Getting product at index {index}: {productNames[index]}");
            return productNames[index];
        }
    }
}
