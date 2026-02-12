using BetssonChallenge.Utils;
using FluentAssertions;
using TechTalk.SpecFlow;

namespace BetssonChallenge.Steps
{
    [Binding]
    public class NavigationSteps : StepDefinitions
    {
        public NavigationSteps(ScenarioContext context) : base(context)
        {
        }

        [Given("I am on the cart page")]
        public void GivenIAmOnTheCartPage()
        {
            ProductsPage.ClickCartIcon();
            CartPage.IsCartPageDisplayed().Should().BeTrue();
        }

        [When("I click the cart icon")]
        public void WhenIClickCartIcon()
        {
            ProductsPage.ClickCartIcon();
        }

        [When("I click the continue shopping button")]
        public void WhenIClickContinueShoppingButton()
        {
            CartPage.ClickContinueShoppingButton();
        }

        [When("I filter products by \"(.*)\"")]
        public void WhenIFilterProductsBy(string filterOption)
        {
            ProductsPage.ClickFilterButton();
            ProductsPage.SelectSortOption(filterOption);
        }

        [Then("I see the cart page")]
        public void ThenISeeCartPage()
        {
            CartPage.IsCartPageDisplayed().Should().BeTrue();
        }

        [Then("I see the products page")]
        public void ThenISeeProductsPage()
        {
            ProductsPage.IsProductsPageDisplayed().Should().BeTrue();
        }

        [Then("the products are sorted alphabetically")]
        public void ThenProductsAreSortedAlphabetically()
        {
            ProductsPage.AreProductsSortedAlphabetically(ascending: true).Should().BeTrue();
        }

        [Then("the products are sorted alphabetically in reverse")]
        public void ThenProductsAreSortedAlphabeticallyInReverse()
        {
            ProductsPage.AreProductsSortedAlphabetically(ascending: false).Should().BeTrue();
        }

        [Then("the products are sorted by price")]
        public void ThenProductsAreSortedByPrice()
        {
            ProductsPage.AreProductsSortedByPrice(ascending: true).Should().BeTrue();
        }

        [Then("the products are sorted by price in descending order")]
        public void ThenProductsAreSortedByPriceDescending()
        {
            ProductsPage.AreProductsSortedByPrice(ascending: false).Should().BeTrue();
        }
    }
}
