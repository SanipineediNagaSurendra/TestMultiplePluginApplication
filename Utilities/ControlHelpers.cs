using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestMultiplePluginApplication.Drivers;

namespace TestMultiplePluginApplication.Utilities
{
    internal class ControlHelpers
    {
       private readonly WaitingHelpers? helpers;


        public ControlHelpers()
        {
            helpers = new WaitingHelpers();
        }

        public IWebElement GetElement(By locator)
        {
            return helpers.WaitUntilElementIsVisible(locator);
        }

        public IReadOnlyCollection<IWebElement> GetElements(By locator)
        {
            return helpers.WaitUntilElementsIsVisible(locator);
        }
        
        public void SafeClick(By locator)
        {
            helpers.WaitUntilElementIsVisible(locator).Click();
        }

        public void EnterText(By locator, string text)
        {
            helpers.WaitUntilElementIsVisible(locator).SendKeys(text);
        }

        public void GetUrl(string url)
        {
            // DriverFactory._driver.Navigate().GoToUrl(url);
            helpers.GetUrl(url);
        }

        public void ClearTheText(By locator)
        {
            helpers.WaitUntilElementIsVisible(locator).Clear();
        }

        public bool IsVisible(By locator)
        {
            return helpers.WaitUntilElementIsVisible(locator).Displayed;
        }

        public bool IsSelected(By locator)
        {
            return helpers.WaitUntilElementIsVisible(locator).Selected;
        }

        public bool IsEnable(By locator)
        {
            return helpers.WaitUntilElementIsVisible(locator).Enabled;
        }

        public string GetText(By locator)
        {
            return helpers.WaitUntilElementIsVisible(locator).Text;
        }

        public string GetAttributeElement(By locator, string attributeName)
        {
            return helpers.WaitUntilElementIsVisible(locator).GetAttribute(attributeName);
        }
    }
}

