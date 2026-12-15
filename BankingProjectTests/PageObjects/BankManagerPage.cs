using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BankingProjectTests.PageObjects
{
    public class BankManagerPage : BasePage
    {
        // Локатори елементів сторінки
        private readonly By _openAccountTabBtn = By.CssSelector("button[ng-click='openAccount()']");
        private readonly By _customerDropdown = By.Id("userSelect");
        private readonly By _currencyDropdown = By.Id("currency");
        private readonly By _processBtn = By.CssSelector("button[type='submit']");

        public BankManagerPage(IWebDriver driver) : base(driver) { }

        public void ClickOpenAccountTab()
        {
            WaitForElement(_openAccountTabBtn).Click();
        }

        public void SelectCustomer(string customerName)
        {
            var dropdownElement = WaitForElement(_customerDropdown);
            var select = new SelectElement(dropdownElement);
            select.SelectByText(customerName);
        }

        public void SelectCurrency(string currency)
        {
            var dropdownElement = WaitForElement(_currencyDropdown);
            var select = new SelectElement(dropdownElement);
            select.SelectByText(currency);
        }

        public void ClickProcess()
        {
            WaitForElement(_processBtn).Click();
        }

        // Отримуємо текст зі спливаючого вікна браузера (Alert) і закриваємо його
        public string GetAlertTextAndAccept()
        {
            IAlert alert = Wait.Until(d => d.SwitchTo().Alert());
            string alertText = alert.Text;
            alert.Accept();
            return alertText;
        }
    }
}