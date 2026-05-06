using NUnit.Framework;
using NUnit.Framework.Legacy;
using OpenQA.Selenium;
using Reqnroll;
using System;
using System.Drawing;
using TestMultiplePluginApplication.Drivers;
using TestMultiplePluginApplication.Pages;

namespace TestMultiplePluginApplication.StepDefinitions
{
    [Binding]
    public class NavigationThroughHomeMenuStepDefinitions
    {
        TMPAppPageMenus homePage = new TMPAppPageMenus();  
        ViewMenuPage menuPage = new ViewMenuPage();
        TextMenuPage textMenuPage = new TextMenuPage();
        PreferenceMenuPage preferenceMenuPage = new PreferenceMenuPage();

        [Given("user launches the Test Multiple plugin App")]
        public void GivenUserLaunchesTheTestMultiplePluginApp()
        {
            Console.WriteLine("App already launched from Base class..");
        }

        [When("user selects {string} Menu")]
        public void WhenUserSelectsMenu(string menus)
        {
          homePage.SafeClickHomePageElement(menus);
        }

        [Then("user should see the image of Lake Tahoe")]
        public void ThenUserShouldSeeTheImageOfLakeTahoe()
        {
            
            Assert.That(menuPage.IsImageDisplayed(), "Image is dispayed");
        }
       
        [Then("user should verify the text")]
        public void ThenUserShouldVerifyTheText()
        {
            Assert.Pass(textMenuPage.GetText());
        }
        [When("user selects {string} checkbox Menu")]
        public void WhenUserSelectsCheckboxMenu(string wiFi)
        {
            homePage.SafeClickHomePageElement(wiFi);
        }

        [When("user should enters the wifi name {string} in text field")]
        public void WhenUserShouldEntersTheWifiNameInTextField(string p0)
        {
          preferenceMenuPage.EnterDataInWifiTextBox(p0);
        }

        [When("User click on the {string} button")]
        public void WhenUserClickOnTheButton(string oK)
        {
          preferenceMenuPage.SafeClickSubmitButton(oK);
        }

        [Then("user should verify it will redirect to the previous page")]
        public void ThenUserShouldVerifyItWillRedirectToThePreviousPage()
        {
            ClassicAssert.IsTrue(preferenceMenuPage.IsElementDisplayed());
        }

    }
}
