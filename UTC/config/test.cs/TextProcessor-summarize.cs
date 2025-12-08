using NUnit.Framework;
using System;
using System.Linq;
using Config;   

namespace Tests
{
    /// <summary>
    /// Test cases for TextProcessor.summarize method
    /// </summary>
    public class TestTextProcessorSummarize
    {
        private TextProcessor processor;

        [SetUp]
        public void SetUp()
        {
            processor = new TextProcessor();
        }

        [Test]
        public void Test_Summarize_NormalText()
        {
            string text =
                "Machine learning is AI. It helps computers learn from data. " +
                "Used in vision, NLP, recommendation. Deep learning is powerful. " +
                "Neural networks are complex.";

            string result = processor.Summarize(text, n: 3);

            Assert.IsInstanceOf<string>(result);
            Assert.IsTrue(result.Contains("Machine learning"));
            Assert.IsTrue(result.Contains("computers learn"));
        }

        [Test]
        public void Test_Summarize_EmptyText()
        {
            string result = processor.Summarize("", n: 3);
            Assert.AreEqual("", result);
        }

        [Test]
        public void Test_Summarize_CustomN()
        {
            string text = "First sentence. Second sentence. Third sentence. Fourth sentence.";

            string result = processor.Summarize(text, n: 2);

            Assert.IsInstanceOf<string>(result);

            // Rough check: count sentences
            var sentences = result
                .Split('.', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .ToList();

            Assert.LessOrEqual(sentences.Count, 2);
        }

        [Test]
        public void Test_Summarize_WithStopwords()
        {
            string text =
                "The cat is on the mat. The dog is in the house. " +
                "The bird is in the tree.";

            string result = processor.Summarize(text, n: 2);

            Assert.IsInstanceOf<string>(result);
            Assert.IsNotEmpty(result);
        }

        [Test]
        public void Test_Summarize_SingleSentence()
        {
            string text = "This is a single sentence.";

            string result = processor.Summarize(text, n: 3);

            Assert.AreEqual("This is a single sentence.", result);
        }

        [Test]
        public void Test_Summarize_NoNonStopwords()
        {
            string text = "The is a. The is the. The is on.";

            string result = processor.Summarize(text, n: 2);

            Assert.IsInstanceOf<string>(result);
        }
    }
}
