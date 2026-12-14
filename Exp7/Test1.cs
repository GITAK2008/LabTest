using LabLibrary;

namespace Exp7
{
    [TestClass]
    public sealed class Test1
    {

        [TestMethod]
        public void Area_3_4_5()
        {
            Assert.AreEqual(6, Triangle.Area(3, 4, 5, 2), 1e-9);
        }

        [TestMethod]
        public void Area_5_5_6()
        {
            Assert.AreEqual(12, Triangle.Area(5, 5, 6, 2), 1e-9);
        }

        [TestMethod]
        public void Area_RoundingTo2()
        {
            Assert.AreEqual(2.9, Triangle.Area(2, 3, 4, 2), 1e-9);
        }

        [TestMethod]
        public void Area_RoundingTo3()
        {
            Assert.AreEqual(2.905, Triangle.Area(2, 3, 4, 3), 1e-9);
        }

        [TestMethod]
        public void Area_Equilateral()
        {
            Assert.AreEqual(0.433, Triangle.Area(1, 1, 1, 3), 1e-9);
        }

        [TestMethod]
        public void Area_PrecisionZero()
        {
            Assert.AreEqual(3, Triangle.Area(2, 3, 4, 0), 1e-9);
        }

        [TestMethod]
        public void Area_NegativePrecision_Throws()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Triangle.Area(3, 4, 5, -1));
        }
    }
}
