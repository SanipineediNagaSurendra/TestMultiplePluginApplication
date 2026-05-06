using OpenQA.Selenium;
using TestMultiplePluginApplication.Utilities;

namespace TestMultiplePluginApplication.Pages
{
    internal class TextMenuPage
    {
        private readonly ControlHelpers controlHelpers;

        public TextMenuPage()
        {
            controlHelpers = new ControlHelpers();
        }

        protected By TextMenuElements() => By.Id("io.appium.android.apis:id/text1");


        public string GetText()
        {
            return controlHelpers.GetText(TextMenuElements());
        }
    }
}
