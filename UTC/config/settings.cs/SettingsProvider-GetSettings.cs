using NUnit.Framework;
using System.Collections.Generic;
using Config;  

namespace Tests
{
    /// <summary>
    /// Test cases for get_settings function
    /// </summary>
    public class TestGetSettings
    {
        [Test]
        public void Test_GetSettings_ReturnsDictionary()
        {
            var settings = SettingsProvider.GetSettings();

            Assert.IsInstanceOf<Dictionary<string, object>>(settings);
            Assert.IsTrue(settings.ContainsKey("base_dir"));
            Assert.IsTrue(settings.ContainsKey("log_level"));
        }
    }
}
