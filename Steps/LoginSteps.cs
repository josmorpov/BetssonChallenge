using BetssonChallenge.Config;
using BetssonChallenge.Utils;
using FluentAssertions;
using TechTalk.SpecFlow;
using static BetssonChallenge.Drivers.AppiumDriverManager;

namespace BetssonChallenge.Steps
{
    [Binding]
    public class LoginSteps : StepDefinitions
    {
        private const string STANDARD_USER = TestData.Users.STANDARD_USER;
        private const string PASSWORD = TestData.Users.PASSWORD;

        public LoginSteps(ScenarioContext context) : base(context)
        {
        }

        [Given("the app is open")]
        public void GivenTheAppIsOpen()
        {
            Start();
            LoginPage.IsLoginPageDisplayed().Should().BeTrue();
        }

        [Given("I have logged in with valid credentials")]
        public void GivenIHaveLoggedIn()
        {
            Start();
            LoginPage.EnterUsername(STANDARD_USER);
            LoginPage.EnterPassword(PASSWORD);
            LoginPage.ClickLoginButton();
        }

        [When("I enter username \"(.*)\" and password \"(.*)\"")]
        public void WhenIEnterCredentials(string username, string password)
        {
            LoginPage.EnterUsername(username);
            LoginPage.EnterPassword(password);
        }

        [When("I enter valid standard user credentials")]
        public void WhenIEnterValidStandardUserCredentials()
        {
            LoginPage.EnterUsername(STANDARD_USER);
            LoginPage.EnterPassword(PASSWORD);
        }

        [When("I enter invalid username with valid password")]
        public void WhenIEnterInvalidUsernameWithValidPassword()
        {
            LoginPage.EnterUsername(TestData.Users.INVALID_USER);
            LoginPage.EnterPassword(PASSWORD);
        }

        [When("I enter valid username with invalid password")]
        public void WhenIEnterValidUsernameWithInvalidPassword()
        {
            LoginPage.EnterUsername(STANDARD_USER);
            LoginPage.EnterPassword(TestData.Users.INVALID_PASSWORD);
        }

        [When("I enter locked out user credentials")]
        public void WhenIEnterLockedOutUserCredentials()
        {
            LoginPage.EnterUsername(TestData.Users.LOCKED_OUT_USER);
            LoginPage.EnterPassword(TestData.Users.PASSWORD);
        }

        [When("I enter empty username with valid password")]
        public void WhenIEnterEmptyUsernameWithValidPassword()
        {
            LoginPage.EnterUsername("");
            LoginPage.EnterPassword(PASSWORD);
        }

        [When("I enter valid username with empty password")]
        public void WhenIEnterValidUsernameWithEmptyPassword()
        {
            LoginPage.EnterUsername(STANDARD_USER);
            LoginPage.EnterPassword("");
        }

        [When("I enter empty username and empty password")]
        public void WhenIEnterEmptyUsernameAndEmptyPassword()
        {
            LoginPage.EnterUsername("");
            LoginPage.EnterPassword("");
        }

        [When("I click the login button")]
        public void WhenIClickLoginButton()
        {
            LoginPage.ClickLoginButton();
        }

        [Then("I see an error message containing \"(.*)\"")]
        public void ThenISeeErrorMessage(string expectedText)
        {
            LoginPage.SetExpectedErrorMessage(expectedText);
            LoginPage.IsErrorMessageDisplayed().Should().BeTrue();
            string actualError = LoginPage.GetErrorMessage();
            actualError.Should().Contain(expectedText);
        }
    }
}
