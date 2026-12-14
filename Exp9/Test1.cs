using LabLibrary;

namespace Exp9
{
    [TestClass]
    public sealed class Test1
    {

        [TestMethod]
        public void Sum_AllElements()
        {
            ArithmeticProgression p = new ArithmeticProgression(2, 5, 3);
            Assert.AreEqual(40, p.Sum(), 1e-9);
            Assert.AreEqual(40, p.Sum(5), 1e-9);
        }

        [TestMethod]
        public void Sum_FirstThreeElements()
        {
            ArithmeticProgression p = new ArithmeticProgression(2, 5, 3);
            Assert.AreEqual(15, p.Sum(3), 1e-9);
        }

        [TestMethod]
        public void Sum_ZeroElements()
        {
            ArithmeticProgression p = new ArithmeticProgression(2, 5, 3);
            Assert.AreEqual(0, p.Sum(0), 1e-9);
        }

        [TestMethod]
        public void Sum_NegativeDifference()
        {
            ArithmeticProgression p = new ArithmeticProgression(10, 3, -2);
            Assert.AreEqual(24, p.Sum(), 1e-9);
        }

        [TestMethod]
        public void Sum_FractionalDifference()
        {
            ArithmeticProgression p = new ArithmeticProgression(1, 4, 0.5);
            Assert.AreEqual(7, p.Sum(), 1e-9);
        }

        [TestMethod]
        public void ToArray_FiveElements()
        {
            ArithmeticProgression p = new ArithmeticProgression(2, 5, 3);
            CollectionAssert.AreEqual(new double[] { 2, 5, 8, 11, 14 }, p.ToArray());
        }
     
        [TestMethod]
        public void ToArray_SingleElement()
        {
            ArithmeticProgression p = new ArithmeticProgression(7, 1, 3);
            CollectionAssert.AreEqual(new double[] { 7 }, p.ToArray());
        }

        [TestMethod]
        public void ToArray_FractionalDifference()
        {
            ArithmeticProgression p = new ArithmeticProgression(1, 4, 0.5);
            CollectionAssert.AreEqual(new double[] { 1, 1.5, 2, 2.5 }, p.ToArray());
        }

        [TestMethod]
        public void Sum_CountOutOfRange_Throws()
        {
            ArithmeticProgression p = new ArithmeticProgression(2, 5, 3);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => p.Sum(6));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => p.Sum(-1));
        }
    }
}
