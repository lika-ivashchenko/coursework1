using System;
using System.Collections.Generic;

namespace ArraySearch
{
    /// <summary>
    /// Відповідає за генерацію унікального відсортованого масиву цілих чисел.
    /// </summary>
    public class ArrayGenerator
    {
        private static readonly Random _rng = new Random();

        /// <summary>
        /// Генерує масив з <paramref name="size"/> унікальних випадкових цілих чисел,
        /// відсортованих за зростанням.
        /// </summary>
        /// <param name="size">Кількість елементів (100 – 50 000).</param>
        /// <returns>Відсортований масив унікальних чисел.</returns>
        public int[] Generate(int size)
        {
            if (size < 100 || size > 50_000)
                throw new ArgumentOutOfRangeException(nameof(size), "Розмір масиву має бути від 100 до 50 000.");

            // Діапазон генерації: у 5 разів більший за розмір
            int rangeMax = size * 5;

            var set = new HashSet<int>(size);
            while (set.Count < size)
                set.Add(_rng.Next(1, rangeMax + 1));

            int[] array = new int[size];
            set.CopyTo(array);
            Array.Sort(array);
            return array;
        }
    }
}
