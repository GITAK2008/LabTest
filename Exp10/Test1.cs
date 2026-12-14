using LabLibrary;

namespace Exp10
{
    [TestClass]
    public sealed class Test1
    {
        private const double Delta = 1e-9;

        [TestMethod]
        public void ToFahrenheit_FreezingPoint()
        {
            AirTemperature t = new AirTemperature(0);
            Assert.AreEqual(32, t.ToFahrenheit(), Delta);
        }

        [TestMethod]
        public void ToFahrenheit_BoilingPoint()
        {
            AirTemperature t = new AirTemperature(100);
            Assert.AreEqual(212, t.ToFahrenheit(), Delta);
        }

        [TestMethod]
        public void ToFahrenheit_NegativeForty()
        {
            AirTemperature t = new AirTemperature(-40);
            Assert.AreEqual(-40, t.ToFahrenheit(), Delta);
        }

        [TestMethod]
        public void ToFahrenheit_BodyTemperature()
        {
            AirTemperature t = new AirTemperature(36.6);
            Assert.AreEqual(97.88, t.ToFahrenheit(), Delta);
        }

        [TestMethod]
        public void ToFahrenheit_NegativeTemperature()
        {
            AirTemperature t = new AirTemperature(-10);
            Assert.AreEqual(14, t.ToFahrenheit(), Delta);
        }

        [TestMethod]
        public void ToKelvin_FreezingPoint()
        {
            AirTemperature t = new AirTemperature(0);
            Assert.AreEqual(273.15, t.ToKelvin(), Delta);
        }

        [TestMethod]
        public void ToKelvin_BoilingPoint()
        {
            AirTemperature t = new AirTemperature(100);
            Assert.AreEqual(373.15, t.ToKelvin(), Delta);
        }

        [TestMethod]
        public void ToKelvin_AbsoluteZero()
        {
            AirTemperature t = new AirTemperature(-273.15);
            Assert.AreEqual(0, t.ToKelvin(), Delta);
        }

        [TestMethod]
        public void ToKelvin_NegativeTemperature()
        {
            AirTemperature t = new AirTemperature(-100);
            Assert.AreEqual(173.15, t.ToKelvin(), Delta);
        }

        [TestMethod]
        public void ToReaumur_FreezingPoint()
        {
            AirTemperature t = new AirTemperature(0);
            Assert.AreEqual(0, t.ToReaumur(), Delta);
        }

        [TestMethod]
        public void ToReaumur_BoilingPoint()
        {
            AirTemperature t = new AirTemperature(100);
            Assert.AreEqual(80, t.ToReaumur(), Delta);
        }

        [TestMethod]
        public void ToReaumur_NegativeForty()
        {
            AirTemperature t = new AirTemperature(-40);
            Assert.AreEqual(-32, t.ToReaumur(), Delta);
        }

        [TestMethod]
        public void ToReaumur_BodyTemperature()
        {
            AirTemperature t = new AirTemperature(36.6);
            Assert.AreEqual(29.28, t.ToReaumur(), Delta);
        }

        [TestMethod]
        public void AllScales_RoomTemperature()
        {
            AirTemperature t = new AirTemperature(20);
            Assert.AreEqual(68, t.ToFahrenheit(), Delta);
            Assert.AreEqual(293.15, t.ToKelvin(), Delta);
            Assert.AreEqual(16, t.ToReaumur(), Delta);
        }

        [TestMethod]
        public void AllScales_FractionalTemperature()
        {
            AirTemperature t = new AirTemperature(37.5);
            Assert.AreEqual(99.5, t.ToFahrenheit(), Delta);
            Assert.AreEqual(310.65, t.ToKelvin(), Delta);
            Assert.AreEqual(30, t.ToReaumur(), Delta);
        }

        [TestMethod]
        public void DefaultConstructor_ZeroCelsius()
        {
            AirTemperature t = new AirTemperature();
            Assert.AreEqual(0, t.Celsius, Delta);
            Assert.AreEqual(32, t.ToFahrenheit(), Delta);
            Assert.AreEqual(273.15, t.ToKelvin(), Delta);
            Assert.AreEqual(0, t.ToReaumur(), Delta);
        }

        [TestMethod]
        public void Celsius_ChangeAffectsConversions()
        {
            AirTemperature t = new AirTemperature();
            t.Celsius = 25;
            Assert.AreEqual(25, t.Celsius, Delta);
            Assert.AreEqual(77, t.ToFahrenheit(), Delta);
            Assert.AreEqual(298.15, t.ToKelvin(), Delta);
            Assert.AreEqual(20, t.ToReaumur(), Delta);
        }
    }
}
