using System;

namespace LabLibrary
{
    public class AirTemperature
    {
        // Температура воздуха в градусах по шкале Цельсия.
        public double Celsius { get; set; }

        public AirTemperature()
        {
        }

        public AirTemperature(double celsius)
        {
            Celsius = celsius;
        }

        /// <summary>
        /// Переводит температуру в шкалу Фаренгейта: F = C * 9 / 5 + 32.
        /// </summary>
        public double ToFahrenheit()
        {
            return Celsius * 9.0 / 5.0 + 32;
        }

        /// <summary>
        /// Переводит температуру в шкалу Кельвина: K = C + 273.15.
        /// </summary>
        public double ToKelvin()
        {
            return Celsius + 273.15;
        }

        /// <summary>
        /// Переводит температуру в шкалу Реомюра: R = C * 4 / 5.
        /// </summary>
        public double ToReaumur()
        {
            return Celsius * 4.0 / 5.0;
        }
    }
}
