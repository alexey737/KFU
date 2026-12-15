using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using lab_10;
using System.Reflection.Metadata;

namespace CalculatorTests
{
    [TestClass]
    public class QuadraticEquationTest
    {
        QuadraticEquation eq = null!;

        [TestInitialize]
        public void Setup()
        {
            eq = new QuadraticEquation();
        }

        [TestMethod]
        public void Equation_TwoRoots()
        {
            var roots = eq.FindRoots(1, -5, 6);

            Assert.AreEqual(2, roots.Length);
            Assert.IsTrue(roots.Contains(2));
            Assert.IsTrue(roots.Contains(3));
        }

        [TestMethod]
        public void QuadraticEquation_OneRoot()
        {
            var roots = eq.FindRoots(1, -4, 4);

            Assert.AreEqual(1, roots.Length);
            Assert.AreEqual(2, roots[0]);
        }

        [TestMethod]
        public void Equation_NoRoots()
        {
            var roots = eq.FindRoots(1, 1, 1);

            Assert.AreEqual(0, roots.Length);
        }
    }
}
