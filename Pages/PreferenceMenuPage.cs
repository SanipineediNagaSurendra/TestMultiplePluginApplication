using OpenQA.Selenium;
using TestMultiplePluginApplication.Utilities;

namespace TestMultiplePluginApplication.Pages
{
    internal class PreferenceMenuPage  
    {
        private readonly ControlHelpers controlHelpers;
     
           
        
        public PreferenceMenuPage()
        {
            controlHelpers = new ControlHelpers();
           
        }

        protected By EnterDataInWifiSettingsPage() => By.ClassName("android.widget.EditText");
        protected By AppSubmitButtons(string btn) => By.XPath($"//android.widget.Button[@text = '{btn}']");

        protected By EnterDataInWifiSettingsPages() => By.XPath("//android.widget.TextView[@text = 'WiFi settings']");


        public void EnterDataInWifiTextBox(string data)
        {
            controlHelpers.EnterText(EnterDataInWifiSettingsPage(), data);
        }

        public void SafeClickSubmitButton(string btn)
        {
            controlHelpers.SafeClick(AppSubmitButtons(btn));
        }
        public bool IsElementDisplayed()
        {

            return controlHelpers.IsVisible(EnterDataInWifiSettingsPages());
            
        }
    }
}
