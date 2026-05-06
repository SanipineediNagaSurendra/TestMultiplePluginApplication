using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestMultiplePluginApplication.Drivers
{
    internal class Capabilities
    {
        public string platformName { get; set; }

        public string automationName { get; set; }

        public string deviceName { get; set; }

        public string app { get; set; }

       // public string appActivity { get; set; }

        public bool noReset { get; set; }

        public string serverUrl { get; set; }
    }
}
