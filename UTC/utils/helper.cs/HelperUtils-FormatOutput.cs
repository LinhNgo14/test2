using NUnit.Framework;

namespace UnitTests
{
    [TestFixture]
    public class TestFormatOutput
    {
        [Test]
        public void Test_FormatOutput()
        {
            string text = "hello world";
            string result = Helper.FormatOutput(text);

            Assert.AreEqual("HELLO WORLD", result);
        }
    }
}
