using System;

namespace LabLibrary
{
    public static class Triangle
    {
        /// <summary>
        /// Вычисляет площадь треугольника по трём сторонам (формула Герона)
        /// и округляет результат до precision знаков после запятой.
        /// </summary>
        public static double Area(double a, double b, double c, int precision)
        {
            if (precision < 0 || precision > 15)
                throw new ArgumentOutOfRangeException(nameof(precision), "Точность должна быть от 0 до 15 знаков после запятой.");

            double p = (a + b + c) / 2;
            double area = Math.Sqrt(p * (p - a) * (p - b) * (p - c));
            return Math.Round(area, precision, MidpointRounding.AwayFromZero);
        }
    }
}
