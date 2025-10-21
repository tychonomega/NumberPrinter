using NumberPrinter.Services;
using NUnit.Framework.Legacy;

namespace Tests
{
    public class NumericGeneratorTests
    {
        NumericOutputGenerator _generator;
        [SetUp]
        public void Setup()
        {
            _generator = new NumericOutputGenerator("Testington");

        }

        [TestCase(1, "1")]
        [TestCase(3, "fizz")]
        [TestCase(5, "buzz")]
        [TestCase(7, "pop")]
        [TestCase(15, "fizzbuzz")]
        [TestCase(21, "fizzpop")]
        [TestCase(35, "buzzpop")]
        [TestCase(105, "Testington")]
        //Assumption that negative numbers follow the pattern
        [TestCase(-3, "fizz")]
        //.....so on so forth, add TestCases as criteria change
        public void ShouldEqual(int i, string value)
        {
            Assert.That(_generator.GenerateOutputForNumber(i), Is.EqualTo(value));            
        }


        [TestCase(4000, true)]
        [TestCase(-4000, true)]
        [TestCase(3001, true)]
        [TestCase(-3001, true)]
        [TestCase(5, false)]
        //Just as an example, a hypothetical arbitrary limit
        public void ShouldThrowException(int i, bool shouldThrow )
        {
            if (shouldThrow)
            {
                Assert.Throws(Is.TypeOf(typeof(ArgumentException)), () => _generator.GenerateOutputForNumber(i));
            }
            else
            {
                Assert.DoesNotThrow(() => _generator.GenerateOutputForNumber(i));
            }

        }
    }
}
