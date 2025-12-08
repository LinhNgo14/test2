using NUnit.Framework;
using MyApp;   

namespace Tests
{
    /// <summary>
    /// Test cases for Application.initialize method
    /// </summary>
    public class TestApplicationInitialize
    {
        [Test]
        public void Test_Initialize()
        {
            var app = new Application();

            var (config, settings) = app.Initialize();

            Assert.IsNotNull(config);
            Assert.IsNotNull(settings);

            Assert.IsNotNull(app.Config);
            Assert.IsNotNull(app.Settings);
        }
    }
}
