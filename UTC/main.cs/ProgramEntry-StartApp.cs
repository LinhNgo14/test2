using NUnit.Framework;

namespace UnitTests
{
    [TestFixture]
    public class TestStartApp
    {
        [Test]
        public void Test_StartApp()
        {
            var result = Application.StartApp();
            Assert.IsNotNull(result);
        }
    }
}
