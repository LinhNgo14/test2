using NUnit.Framework;
using System.Collections.Generic;

namespace UnitTests
{
    [TestFixture]
    public class TestLoadConfig
    {
        [Test]
        public void Test_LoadConfig()
        {
            var config = Helper.LoadConfig();

            Assert.IsNotNull(config);
            Assert.IsInstanceOf<Dictionary<string, object>>(config);
        }
    }
}
