using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using lab_10;
namespace CalculatorTests
{
    [TestClass]
    public class CalculatorTest
    {
        Calculator calc;
        
        [TestInitialize]
        public void Setup()
        {
            calc = new Calculator();
        }

        [TestMethod]
        public void Add_2and6_returned8()
        {
            int result = calc.Add(2, 6);
            Assert.AreEqual(8, result);
        }

        [TestMethod]
        public void Add_IsPositive()
        {
            int result = calc.Add(5, 7);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void Substraction_10and4_returned6()
        {
            int result = calc.Subtraction(10, 4);
            Assert.AreEqual(6, result);
        }

        [TestMethod]
        public void Substraction_IsNegative()
        {
            int result = calc.Subtraction(3, 5);
            Assert.IsTrue(result < 0);
        }

        [TestMethod]
        public void Multiplication_3and4_returned12()
        {
            int result = calc.Multiplication(3, 4);
            Assert.AreEqual(12, result);
        }

        [TestMethod]
        public void Multiplication_IsInstanceOfType()
        {
            var result = calc.Multiplication(2, 2);
            Assert.IsInstanceOfType(result, typeof(int));
        }

        [TestMethod]
        public void Division_10and2_returned5()
        {
            int result = calc.Division(10, 2);
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        public void Division_IsTrue()
        {
            int result = calc.Division(9, 3);
            Assert.IsTrue(result == 3);
        }
    }
}

