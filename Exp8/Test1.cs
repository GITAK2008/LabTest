using LabLibrary;

namespace Exp8
{
    [TestClass]
    public sealed class Test1
    {

        [TestMethod]
        public void Perimeter_10_5()
        {
            Rectangle rect = new Rectangle(0, 0, 10, 5);
            Assert.AreEqual(30, rect.Perimeter(), 1e-9);
        }

        [TestMethod]
        public void Area_10_5()
        {
            Rectangle rect = new Rectangle(0, 0, 10, 5);
            Assert.AreEqual(50, rect.Area(), 1e-9);
        }

        [TestMethod]
        public void PerimeterAndArea_OffsetCorner()
        {
            Rectangle rect = new Rectangle(2, 3, 4, 6);
            Assert.AreEqual(20, rect.Perimeter(), 1e-9);
            Assert.AreEqual(24, rect.Area(), 1e-9);
        }

        [TestMethod]
        public void PointInside_True()
        {
            Rectangle rect = new Rectangle(0, 0, 10, 5);
            Assert.IsTrue(rect.IsPointInside(5, 2));
        }

        [TestMethod]
        public void PointOnBorder_True()
        {
            Rectangle rect = new Rectangle(0, 0, 10, 5);
            Assert.IsTrue(rect.IsPointInside(0, 0));
            Assert.IsTrue(rect.IsPointInside(10, 5));
            Assert.IsTrue(rect.IsPointInside(5, 0));
        }

        [TestMethod]
        public void PointOutside_False()
        {
            Rectangle rect = new Rectangle(0, 0, 10, 5);
            Assert.IsFalse(rect.IsPointInside(11, 2));
            Assert.IsFalse(rect.IsPointInside(5, 5.1));
            Assert.IsFalse(rect.IsPointInside(-1, -1));
        }

        [TestMethod]
        public void PointInside_OffsetCorner()
        {
            Rectangle rect = new Rectangle(2, 3, 4, 6);
            Assert.IsTrue(rect.IsPointInside(4, 6));
            Assert.IsFalse(rect.IsPointInside(1, 6));
            Assert.IsFalse(rect.IsPointInside(4, 10));
        }
    }
}
