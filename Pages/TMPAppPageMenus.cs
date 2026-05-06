using OpenQA.Selenium;
using TestMultiplePluginApplication.Utilities;

namespace TestMultiplePluginApplication.Pages
{
    internal class TMPAppPageMenus
    {
        private readonly ControlHelpers controlHelpers;

        public TMPAppPageMenus()
        {
            controlHelpers = new ControlHelpers();
        }

        protected By HomePageElements(string menu) => By.XPath($"//android.widget.TextView[contains(@text ,  '{menu}')]");

        public void SafeClickHomePageElement(string element)
        {
            try
            {
                controlHelpers.SafeClick(HomePageElements(element));
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
//"appPackage": "io.appium.android.apis",
//  "appActivity": "io.appium.android.apis.ApiDemos",