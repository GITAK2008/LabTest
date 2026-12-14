using System;

namespace LabLibrary
{
    public class Rectangle
    {
        // Координаты левого верхнего угла (ось Y направлена вниз),
        // Length — длина по горизонтали, Width — ширина по вертикали.
        public double X { get; set; }
        public double Y { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }

        public Rectangle()
        {
        }

        public Rectangle(double x, double y, double length, double width)
        {
            X = x;
            Y = y;
            Length = length;
            Width = width;
        }

        /// <summary>Периметр прямоугольника.</summary>
        public double Perimeter()
        {
            return 2 * (Length + Width);
        }

        /// <summary>Площадь прямоугольника.</summary>
        public double Area()
        {
            return Length * Width;
        }

        /// <summary>
        /// Определяет, попадает ли точка внутрь прямоугольника (граница включительно).
        /// </summary>
        public bool IsPointInside(double pointX, double pointY)
        {
            return pointX >= X && pointX <= X + Length
                && pointY >= Y && pointY <= Y + Width;
        }
    }
}
