using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestMultiplePluginApplication.Utilities;

namespace TestMultiplePluginApplication.Pages
{
    internal class ViewMenuPage
    {
       private readonly ControlHelpers controlHelpers;

        public ViewMenuPage()
        {
            controlHelpers = new ControlHelpers();
        }

        protected By ImageIsDisplayed() => By.XPath("//android.widget.ImageView[@resource-id = 'io.appium.android.apis:id/picture']");

        public bool IsImageDisplayed()
        {
            return controlHelpers.IsVisible(ImageIsDisplayed());
        }

    }
}
