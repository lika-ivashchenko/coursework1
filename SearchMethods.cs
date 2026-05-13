using System;
using System.Diagnostics;
using System.Collections.Generic;

namespace ArraySearch
{
    // Інтерфейс. спільний контракт для всіх методів
    public interface ISearchMethod
    {
        string Name { get; }
        /// <summary>
        /// Шукає <paramref name="target"/> у масиві <paramref name="arr"/>.
        /// Масив має бути відсортованим (крім послідовного методу).
        /// </summary>
        SearchResult Search(int[] arr, int target);
    }
    
    // 1. Послідовний пошук
    public class SequentialSearch : ISearchMethod
    {
        public string Name => "Послідовний пошук";

        public SearchResult Search(int[] arr, int target)
        {
            var sw = Stopwatch.StartNew();
            int foundIndex = -1;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target)
                {
                    foundIndex = i;
                    break;
                }
            }

            sw.Stop();
            return new SearchResult
            {
                MethodName = Name,
                Index = foundIndex,
                ElapsedMs = sw.Elapsed.TotalMilliseconds
            };
        }
    }
    
    // 2. Пошук методом Фібоначчі
    public class FibonacciSearch : ISearchMethod
    {
        public string Name => "Пошук Фібоначчі";

        public SearchResult Search(int[] arr, int target)
        {
            var sw = Stopwatch.StartNew();
            int foundIndex = FibSearch(arr, target);
            sw.Stop();

            return new SearchResult
            {
                MethodName = Name,
                Index = foundIndex,
                ElapsedMs = sw.Elapsed.TotalMilliseconds
            };
        }

        private static int FibSearch(int[] arr, int target)
        {
            int n = arr.Length;

            // Будуємо числа Фібоначчі до розміру масиву
            int fibM2 = 0;  // (m-2)-е число
            int fibM1 = 1;  // (m-1)-е число
            int fibM = fibM2 + fibM1; // m-е число

            while (fibM < n)
            {
                fibM2 = fibM1;
                fibM1 = fibM;
                fibM = fibM2 + fibM1;
            }

            int offset = -1;

            while (fibM > 1)
            {
                int i = Math.Min(offset + fibM2, n - 1);

                if (arr[i] < target)
                {
                    fibM = fibM1;
                    fibM1 = fibM2;
                    fibM2 = fibM - fibM1;
                    offset = i;
                }
                else if (arr[i] > target)
                {
                    fibM = fibM2;
                    fibM1 = fibM1 - fibM2;
                    fibM2 = fibM - fibM1;
                }
                else
                {
                    return i;
                }
            }

            if (fibM1 == 1 && offset + 1 < n && arr[offset + 1] == target)
                return offset + 1;

            return -1;
        }
    }
    
    // 3. Інтерполяційний пошук
    public class InterpolationSearch : ISearchMethod
    {
        public string Name => "Інтерполяційний пошук";

        public SearchResult Search(int[] arr, int target)
        {
            var sw = Stopwatch.StartNew();
            int foundIndex = InterpSearch(arr, target);
            sw.Stop();

            return new SearchResult
            {
                MethodName = Name,
                Index = foundIndex,
                ElapsedMs = sw.Elapsed.TotalMilliseconds
            };
        }

        private static int InterpSearch(int[] arr, int target)
        {
            int lo = 0, hi = arr.Length - 1;

            while (lo <= hi && target >= arr[lo] && target <= arr[hi])
            {
                if (lo == hi)
                    return arr[lo] == target ? lo : -1;

                // Формула інтерполяції
                long range = (long)(arr[hi] - arr[lo]);
                if (range == 0) return arr[lo] == target ? lo : -1;

                int pos = lo + (int)((long)(target - arr[lo]) * (hi - lo) / range);

                if (arr[pos] == target) return pos;
                if (arr[pos] < target) lo = pos + 1;
                else hi = pos - 1;
            }

            return -1;
        }
    }
    
    // 4. Хеш пошук
    public class HashSearch : ISearchMethod
    {
        public string Name => "Пошук Хеш-функцією";

        // Хеш-таблиця будується один раз при першому виклику
        // або при зміні масиву (передається через інтерфейс)
        private int[] _lastArray;
        private Dictionary<int, int> _hashTable;

        public SearchResult Search(int[] arr, int target)
        {
            // Перебудовуємо таблицю, якщо масив змінився
            if (!ReferenceEquals(arr, _lastArray))
            {
                var sw2 = Stopwatch.StartNew();
                _hashTable = new Dictionary<int, int>(arr.Length);
                for (int i = 0; i < arr.Length; i++)
                    _hashTable[arr[i]] = i;
                sw2.Stop();
                _lastArray = arr;
            }

            var sw = Stopwatch.StartNew();
            int foundIndex = _hashTable.TryGetValue(target, out int idx) ? idx : -1;
            sw.Stop();

            return new SearchResult
            {
                MethodName = Name,
                Index = foundIndex,
                ElapsedMs = sw.Elapsed.TotalMilliseconds
            };
        }
    }
}
