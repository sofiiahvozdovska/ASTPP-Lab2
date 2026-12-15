using OpenQA.Selenium;

namespace BankingProjectTests.PageObjects
{
    public class LoginPage : BasePage
    {
        // Локатор кнопки "Bank Manager Login"
        private readonly By _bankManagerLoginBtn = By.CssSelector("button[ng-click='manager()']");

        public LoginPage(IWebDriver driver) : base(driver) { }

        public void Open(string url)
        {
            Driver.Navigate().GoToUrl(url);
        }

        public void ClickBankManagerLogin()
        {
            WaitForElement(_bankManagerLoginBtn).Click();
        }
    }
}