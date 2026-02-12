using BetssonChallenge.Config;
using BetssonChallenge.Utils;
using FluentAssertions;
using TechTalk.SpecFlow;

namespace BetssonChallenge.Steps
{
    [Binding]
    public class CheckoutSteps : StepDefinitions
    {
        public CheckoutSteps(ScenarioContext context) : base(context)
        {
        }

        [Given("I am on the products page")]
        public void GivenIAmOnProductsPage()
        {
            ProductsPage.IsProductsPageDisplayed().Should().BeTrue();
        }

        [When("I add the first available product to the cart")]
        public void WhenIAddFirstAvailableProductToCart()
        {
            var productName = ProductsPage.GetFirstAvailableProductName();
            ProductsPage.AddProductToCart(productName);
            Context["LastAddedProduct"] = productName;
        }

        [When("I add the second available product to the cart")]
        public void WhenIAddSecondAvailableProductToCart()
        {
            var productName = ProductsPage.GetProductNameAtIndex(1);
            ProductsPage.AddProductToCart(productName);
            Context["SecondAddedProduct"] = productName;
        }

        [When("I navigate to the cart page")]
        public void WhenINavigateToCartPage()
        {
            ProductsPage.ClickCartIcon();
        }

        [When("I remove the first product from the cart")]
        public void WhenIRemoveFirstProductFromCart()
        {
            if (Context.TryGetValue("LastAddedProduct", out object? productName) && productName is string name)
            {
                CartPage.RemoveProductFromCart(name);
            }
            else
            {
                CartPage.RemoveProductFromCart("");
            }
        }

        [When("I proceed to checkout")]
        public void WhenIProceedToCheckout()
        {
            CartPage.ClickCheckoutButton();
        }

        [When("I click continue to checkout overview")]
        public void WhenIClickContinueToCheckoutOverview()
        {
            CheckoutPage.ClickContinueButtonAndWaitForOverview();
        }

        [When("I cancel the checkout")]
        public void WhenICancelTheCheckout()
        {
            CheckoutPage.ClickCancelButton();
        }

        [When("I enter checkout information with valid data")]
        public void WhenIEnterCheckoutInfoWithValidData()
        {
            CheckoutPage.EnterFirstName(TestData.Checkout.FIRST_NAME);
            CheckoutPage.EnterLastName(TestData.Checkout.LAST_NAME);
            CheckoutPage.EnterZipCode(TestData.Checkout.ZIP_CODE);
        }

        [When("I enter checkout information with empty first name")]
        public void WhenIEnterCheckoutInfoWithEmptyFirstName()
        {
            CheckoutPage.EnterFirstName("");
            CheckoutPage.EnterLastName(TestData.Checkout.LAST_NAME);
            CheckoutPage.EnterZipCode(TestData.Checkout.ZIP_CODE);
        }

        [When("I enter checkout information with empty last name")]
        public void WhenIEnterCheckoutInfoWithEmptyLastName()
        {
            CheckoutPage.EnterFirstName(TestData.Checkout.FIRST_NAME);
            CheckoutPage.EnterLastName("");
            CheckoutPage.EnterZipCode(TestData.Checkout.ZIP_CODE);
        }

        [When("I enter checkout information with empty zip code")]
        public void WhenIEnterCheckoutInfoWithEmptyZipCode()
        {
            CheckoutPage.EnterFirstName(TestData.Checkout.FIRST_NAME);
            CheckoutPage.EnterLastName(TestData.Checkout.LAST_NAME);
            CheckoutPage.EnterZipCode("");
        }

        [When("I complete the purchase")]
        public void WhenICompletePurchase()
        {
            CheckoutPage.ClickFinishButton();
        }

        [When("I try to continue")]
        public void WhenITryContinue()
        {
            CheckoutPage.ClickContinueButton();
        }

        [Then("the cart contains (\\d+) item(?:s)?")]
        public void ThenCartContainsItems(int expectedCount)
        {
            int actualCount = ProductsPage.GetCartItemCount();
            actualCount.Should().Be(expectedCount);
        }

        [Then("the cart is empty")]
        public void ThenCartIsEmpty()
        {
            int cartCount = ProductsPage.GetCartItemCount();
            if (cartCount == 0)
                return;
            
            ProductsPage.ClickCartIcon();
            CartPage.IsCartEmpty().Should().BeTrue();
        }

        [Then("I see the order confirmation page")]
        public void ThenISeeOrderConfirmation()
        {
            CheckoutPage.IsOrderConfirmationDisplayed().Should().BeTrue();
        }

        [Then("the first product is in the cart")]
        public void ThenFirstProductIsInCart()
        {
            if (Context.TryGetValue("LastAddedProduct", out object? productName) && productName is string name)
            {
                CartPage.IsProductInCart(name).Should().BeTrue();
            }
            else
            {
                throw new Exception("No product was stored in context. Make sure to add a product first.");
            }
        }

        [Then("the second product is in the cart")]
        public void ThenSecondProductIsInCart()
        {
            if (Context.TryGetValue("SecondAddedProduct", out object? productName) && productName is string name)
            {
                CartPage.IsProductInCart(name).Should().BeTrue();
            }
            else
            {
                throw new Exception("No second product was stored in context. Make sure to add a second product first.");
            }
        }

        [Then("I see first name required error message")]
        public void ThenISeeFirstNameRequiredError()
        {
            CheckoutPage.IsFirstNameErrorDisplayed().Should().BeTrue();
        }

        [Then("I see last name required error message")]
        public void ThenISeeLastNameRequiredError()
        {
            CheckoutPage.IsLastNameErrorDisplayed().Should().BeTrue();
        }

        [Then("I see postal code required error message")]
        public void ThenISeePostalCodeRequiredError()
        {
            CheckoutPage.IsPostalCodeErrorDisplayed().Should().BeTrue();
        }
    }
}
