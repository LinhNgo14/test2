using NUnit.Framework;
using System;

namespace UnitTests
{
    [TestFixture]
    public class TestMain
    {
        [Test]
        public void Test_MainExecution()
        {
            try
            {
                Program.Main(Array.Empty<string>()); 
            }
            catch (Exception e)
            {
                Assert.Fail($"Main() raised {e.GetType().Name} unexpectedly: {e.Message}");
            }
        }
    }
}
