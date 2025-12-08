using NUnit.Framework;

namespace UnitTests
{
    [TestFixture]
    public class TestApplicationRun
    {
        [Test]
        public void Test_Run()
        {
            // Arrange
            var app = new Application();

            // Act
            var result = app.Run();

            // Assert
            Assert.IsNotNull(result);
        }
    }
}
