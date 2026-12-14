using LabLibrary;

namespace Exp6
{
    [TestClass]
    public sealed class Test1
    {

        [TestMethod]
        public void FindMin_MixedNumbers()
        {
            double[] numbers = { 3.5, -2, 0, 7.25, -2.5 };
            Assert.AreEqual(-2.5, NumberArray.FindMin(numbers));
        }

        [TestMethod]
        public void FindMin_AllPositive()
        {
            Assert.AreEqual(4, NumberArray.FindMin(new double[] { 10, 4, 8, 4 }));
        }

        [TestMethod]
        public void FindMin_SingleElement()
        {
            Assert.AreEqual(42.5, NumberArray.FindMin(new double[] { 42.5 }));
        }

        [TestMethod]
        public void FindMin_Fractional()
        {
            Assert.AreEqual(0.02, NumberArray.FindMin(new double[] { 0.1, 0.02, 0.3 }), 1e-12);
        }

        [TestMethod]
        public void FindMin_EmptyArray_Throws()
        {
            Assert.ThrowsException<ArgumentException>(() => NumberArray.FindMin(Array.Empty<double>()));
        }

        [TestMethod]
        public void FindMin_Null_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => NumberArray.FindMin(null!));
        }
    }
}
