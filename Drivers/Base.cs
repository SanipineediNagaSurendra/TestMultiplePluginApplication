using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TestMultiplePluginApplication.Drivers
{
    internal class Base
    {
        public void CreateEmulatorDriver()
        {
            var options = new AppiumOptions();

            options.PlatformName = "Android";
            options.DeviceName = "emulator-5554";
            options.AddAdditionalAppiumOption("udid", "emulator-5554");

            options.AddAdditionalAppiumOption("appPackage", "com.example.app");
            options.AddAdditionalAppiumOption("appActivity", "com.example.app.MainActivity");

            options.AddAdditionalAppiumOption("systemPort", 8200); // IMPORTANT
            options.AddAdditionalAppiumOption("automationName", "UiAutomator2");

            var driver = new AndroidDriver(new Uri("http://127.0.0.1:4723"), options);
            DriverFactory._driver = driver;
            DriverFactory._driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        public void CreateRealDeviceDriver()
        {
            var options = new AppiumOptions();

            options.PlatformName = "Android";
            options.DeviceName = "RZ8M91XXXX";
            options.AddAdditionalAppiumOption("udid", "RZ8M91XXXX");

            options.AddAdditionalAppiumOption("appPackage", "com.example.app");
            options.AddAdditionalAppiumOption("appActivity", "com.example.app.MainActivity");

            options.AddAdditionalAppiumOption("systemPort", 8201); // MUST be different
            options.AddAdditionalAppiumOption("automationName", "UiAutomator2");

            var driver =  new AndroidDriver(new Uri("http://127.0.0.1:4723"), options);
            DriverFactory._driver = driver;
            DriverFactory._driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }
        public void CloseTheApp()
        {
            DriverFactory._driver?.Quit();
        }
    }
}
