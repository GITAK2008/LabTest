using System;

namespace LabLibrary
{
    public static class NumberArray
    {
        /// <summary>
        /// Возвращает значение наименьшего элемента одномерного массива чисел.
        /// </summary>
        public static double FindMin(double[] numbers)
        {
            if (numbers == null)
                throw new ArgumentNullException(nameof(numbers));
            if (numbers.Length == 0)
                throw new ArgumentException("Массив не должен быть пустым.", nameof(numbers));

            double min = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < min)
                    min = numbers[i];
            }
            return min;
        }
    }
}
