using NUnit.Framework;
using System.Collections.Generic;

namespace UnitTests
{
    [TestFixture]
    public class TestProcessData
    {
        [Test]
        public void Test_ProcessData_WithDictionary()
        {
            var data = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" }
            };

            var result = Helper.ProcessData(data);

            Assert.IsTrue(result.Contains("Processed"));
            Assert.IsTrue(result.Contains("2"));
        }

        [Test]
        public void Test_ProcessData_Empty()
        {
            var result = Helper.ProcessData(null);

            Assert.AreEqual("No data to process", result);
        }
    }
}
