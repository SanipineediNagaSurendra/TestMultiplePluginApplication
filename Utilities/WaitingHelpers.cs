using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.BrowsingContext;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using TestMultiplePluginApplication.Drivers;

namespace TestMultiplePluginApplication.Utilities
{
    internal class WaitingHelpers
    {
        
        public IWebElement WaitUntilElementIsVisible(By locator, int timeseconds = 10)
        {
            WebDriverWait wait = new WebDriverWait(DriverFactory._driver, TimeSpan.FromSeconds(timeseconds));
            return wait.Until(ExpectedConditions.ElementIsVisible(locator));
        }
        
        public IReadOnlyCollection<IWebElement> WaitUntilElementsIsVisible(By locator, int timeseconds = 10)
        {
            WebDriverWait wait = new WebDriverWait(DriverFactory._driver, TimeSpan.FromSeconds(timeseconds));
            return wait.Until(ExpectedConditions.VisibilityOfAllElementsLocatedBy(locator));
        }

        public void GetUrl(string url, int timeseconds = 10)
        {

            WebDriverWait wait = new WebDriverWait(DriverFactory._driver, TimeSpan.FromSeconds(timeseconds));
            wait.Until(ExpectedConditions.UrlToBe(url));
        }
    }
}
