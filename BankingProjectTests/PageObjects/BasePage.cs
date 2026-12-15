using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace BankingProjectTests.PageObjects
{
    public class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        public BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // Метод для безпечного очікування, поки елемент стане видимим і клікабельним
        protected IWebElement WaitForElement(By locator)
        {
            return Wait.Until(d =>
            {
                var element = d.FindElement(locator);
                return (element != null && element.Displayed && element.Enabled) ? element : null;
            });
        }
    }
}