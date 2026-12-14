using System;

namespace LabLibrary
{
    public class ArithmeticProgression
    {
        // Начальный элемент, число элементов, разность прогрессии.
        public double FirstElement { get; set; }
        public int Count { get; set; }
        public double Difference { get; set; }

        public ArithmeticProgression()
        {
        }

        public ArithmeticProgression(double firstElement, int count, double difference)
        {
            FirstElement = firstElement;
            Count = count;
            Difference = difference;
        }

        /// <summary>
        /// Сумма первых count элементов арифметической прогрессии.
        /// </summary>
        public double Sum(int count)
        {
            if (count < 0 || count > Count)
                throw new ArgumentOutOfRangeException(nameof(count), "Число элементов должно быть от 0 до Count.");

            return count * (2 * FirstElement + (count - 1) * Difference) / 2;
        }

        /// <summary>
        /// Сумма всех элементов прогрессии (Count штук).
        /// </summary>
        public double Sum()
        {
            return Sum(Count);
        }

        /// <summary>
        /// Формирует массив из Count элементов арифметической прогрессии.
        /// </summary>
        public double[] ToArray()
        {
            return ToArray(Count);
        }

        /// <summary>
        /// Формирует массив из указанного числа элементов арифметической прогрессии.
        /// </summary>
        public double[] ToArray(int count)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), "Число элементов не может быть отрицательным.");

            double[] result = new double[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = FirstElement + i * Difference;
            }
            return result;
        }
    }
}
