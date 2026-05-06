using Reqnroll;
using TestMultiplePluginApplication.Drivers;

namespace TestMultiplePluginApplication.Hooks
{
    [Binding]
    public sealed class Hooks1
    {
        Base app = new Base();

        [BeforeScenario("@emulator")]
        public void SetupEmulator()
        {
           app.CreateEmulatorDriver();
        }

        [BeforeScenario("@real")]
        public void SetupRealDevice()
        {
            app.CreateRealDeviceDriver();
        }

        [AfterScenario]
        public void AfterScenario()
        {
          app.CloseTheApp();
        }
    }
}