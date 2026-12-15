using BankingProjectTests.PageObjects;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;

namespace BankingProjectTests.StepDefinitions
{
    [Binding]
    public class OpenAccountSteps
    {
        private readonly LoginPage _loginPage;
        private readonly BankManagerPage _bankManagerPage;
        private string _actualAlertMessage;

        public OpenAccountSteps(IWebDriver driver)
        {
            _loginPage = new LoginPage(driver);
            _bankManagerPage = new BankManagerPage(driver);
        }

        [Given(@"I am on the XYZ Bank login page")]
        public void GivenIAmOnTheXYZBankLoginPage()
        {
            _loginPage.Open("https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login");
        }

        [When(@"I log in as Bank Manager")]
        public void WhenILogInAsBankManager()
        {
            _loginPage.ClickBankManagerLogin();
        }

        [When(@"I navigate to the Open Account tab")]
        public void WhenINavigateToTheOpenAccountTab()
        {
            _bankManagerPage.ClickOpenAccountTab();
        }

        [When(@"I select customer ""(.*)""")]
        public void WhenISelectCustomer(string customerName)
        {
            _bankManagerPage.SelectCustomer(customerName);
        }

        [When(@"I select currency ""(.*)""")]
        public void WhenISelectCurrency(string currency)
        {
            _bankManagerPage.SelectCurrency(currency);
        }

        [When(@"I click the Process button")]
        public void WhenIClickTheProcessButton()
        {
            _bankManagerPage.ClickProcess();
            _actualAlertMessage = _bankManagerPage.GetAlertTextAndAccept();
        }

        [Then(@"I should see a confirmation alert containing ""(.*)""")]
        public void ThenIShouldSeeAConfirmationAlertContaining(string expectedMessagePart)
        {
            Assert.That(_actualAlertMessage, Does.Contain(expectedMessagePart),
                $"Очікувалось повідомлення з текстом '{expectedMessagePart}', але отримано: '{_actualAlertMessage}'");
        }
    }
}
