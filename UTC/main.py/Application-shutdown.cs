using NUnit.Framework;

namespace UnitTests
{
    [TestFixture]
    public class TestApplicationShutdown
    {
        [Test]
        public void Test_Shutdown()
        {
            // Arrange
            var app = new Application();
            app.Initialize();

            // Act
            app.Shutdown();

            // Assert
            Assert.IsNull(app.Config);
            Assert.IsNull(app.Settings);
        }
    }
}
