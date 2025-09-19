using Microsoft.VisualStudio.TestTools.UnitTesting;
using FractionLib;

namespace FractionUnitTest
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            //arrange
            int expectedTop = 0;
            int expectedBottom = 1;
            //act
            Fraction f1 = new Fraction();
            //assert
            Assert.AreEqual(expectedTop, f1.Top, "Have to fix");
            Assert.AreEqual(expectedBottom, f1.Bottom, "have to fix");
        }

        [TestMethod]
        public void ConstrucorTwoArguments()
        {
            //arrange
            int expectedTop = 2;
            int expectedBottom = 5;
            //act
            Fraction f1 = new Fraction(expectedTop, expectedBottom);
            //assert
            Assert.AreEqual(expectedTop, f1.Top, "Have to fix");
            Assert.AreEqual(expectedBottom, f1.Bottom, "have to fix");
        }

        [TestMethod]
        public void Addition()
        {
            int a = 1; int b = 3; int c = 2; int d = 5;
            //arrange
            int expectedBottom = b * d;
            int expectedTop = a * d + b * c;
            Fraction f1 = new Fraction(a, b);
            Fraction f2 = new Fraction(c, d);

            //act
            Fraction f3 = f1 + f2;

            //assert
            Assert.AreEqual(expectedTop, f3.Top);
            Assert.AreEqual(expectedBottom, f3.Bottom);
        }

        [TestMethod]
        public void Subtraction()
        {
            int a = 1; int b = 3; int c = 2; int d = 5;
            //arrange
            int expectedBottom = b * d;
            int expectedTop = a * d - b * c;
            Fraction f1 = new Fraction(a, b);
            Fraction f2 = new Fraction(c, d);

            //act
            Fraction f3 = f1 - f2;

            //assert
            Assert.AreEqual(expectedTop, f3.Top);
            Assert.AreEqual(expectedBottom, f3.Bottom);
        }

        [TestMethod]
        public void Multiplication()
        {
            int a = 1; int b = 3; int c = 2; int d = 5;
            //arrange
            int expectedBottom = b * d;
            int expectedTop = a * c;
            Fraction f1 = new Fraction(a, b);
            Fraction f2 = new Fraction(c, d);

            //act
            Fraction f3 = f1 * f2;

            //assert
            Assert.AreEqual(expectedTop, f3.Top);
            Assert.AreEqual(expectedBottom, f3.Bottom);
        }

        [TestMethod]
        public void division()
        {
            int a = 3454; int b = 338; int c = 232; int d = 533;
            //arrange
            int expectedBottom = b * c;
            int expectedTop = a * d;
            Fraction f1 = new Fraction(a, b);
            Fraction f2 = new Fraction(c, d);

            //act
            Fraction f3 = f1 / f2;

            //assert
            Assert.AreEqual(expectedTop, f3.Top);
            Assert.AreEqual(expectedBottom, f3.Bottom);
        }
    }
}