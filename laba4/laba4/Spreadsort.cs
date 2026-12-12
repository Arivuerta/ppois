using System;
using System.Collections.Generic;
using System.Numerics;

namespace Lab4.Sorting
{
    /// <summary>
    /// Spreadsort — гибрид MSD-поразрядной сортировки и сортировки сравнениями (Стивен Росс, библиотека Boost).
    /// Алгоритм на отрезке:
    ///  1) находим min и max ключей; если они равны — отрезок отсортирован;
    ///  2) число "корзин" выбираем адаптивно: ~log2(n) бит (но не более 11), оставляя старшие биты разности max - min;
    ///  3) раскладываем элементы по корзинам (подсчёт + префиксные суммы, устойчиво);
    ///  4) каждую корзину рекурсивно сортируем; маленькие отрезки (&lt;= 32) — вставками.
    /// Сортировка выполняется по целочисленному ключу long, поэтому для пользовательского типа
    /// нужно передать функцию-селектор ключа. Для int, long и double есть готовые перегрузки.
    /// Эта реализация использует вспомогательные массивы O(n) и устойчива (в оригинале — на месте, неустойчива).
    /// </summary>
    public static class Spreadsort
    {
        private const int SmallSize = 32;
        private const int MaxBinBits = 11;

        public static void Sort(IList<int> list) => Sort<int>(list, x => x);

        public static void Sort(IList<long> list) => Sort<long>(list, x => x);

        /// <summary>Сортировка double по возрастанию; NaN не поддерживается (порядок NaN не определён).</summary>
        public static void Sort(IList<double> list) => Sort<double>(list, DoubleKey);

        /// <summary>Сортирует list по возрастанию ключа, возвращаемого keySelector.</summary>
        public static void Sort<T>(IList<T> list, Func<T, long> keySelector)
        {
            if (list == null) throw new ArgumentNullException(nameof(list));
            if (keySelector == null) throw new ArgumentNullException(nameof(keySelector));
            int n = list.Count;
            if (n < 2) return;

            var items = new T[n];
            var keys = new long[n];
            for (int i = 0; i < n; i++)
            {
                items[i] = list[i];
                keys[i] = keySelector(items[i]);
            }

            SortRange(items, keys, new T[n], new long[n], 0, n);

            for (int i = 0; i < n; i++) list[i] = items[i];
        }

        /// <summary>Отображение double в long с сохранением порядка (в т.ч. для отрицательных чисел).</summary>
        private static long DoubleKey(double d)
        {
            long bits = BitConverter.DoubleToInt64Bits(d);
            return bits ^ ((bits >> 63) & long.MaxValue);
        }

        private static void SortRange<T>(T[] items, long[] keys, T[] tmpItems, long[] tmpKeys, int lo, int hi)
        {
            int n = hi - lo;
            if (n <= SmallSize)
            {
                InsertionSort(items, keys, lo, hi);
                return;
            }

            long min = keys[lo], max = keys[lo];
            for (int i = lo + 1; i < hi; i++)
            {
                if (keys[i] < min) min = keys[i];
                if (keys[i] > max) max = keys[i];
            }
            if (min == max) return;

            ulong range = unchecked((ulong)max - (ulong)min);
            int rangeBits = 64 - BitOperations.LeadingZeroCount(range);
            int binBits = Math.Min(MaxBinBits, BitOperations.Log2((uint)n));
            int shift = Math.Max(0, rangeBits - binBits);
            int bins = (int)(range >> shift) + 1;

            // счётчики -> начала корзин
            var start = new int[bins + 1];
            for (int i = lo; i < hi; i++)
                start[BinOf(keys[i], min, shift) + 1]++;
            for (int b = 0; b < bins; b++)
                start[b + 1] += start[b];

            // устойчивая раскладка по корзинам через вспомогательные массивы
            var next = new int[bins];
            Array.Copy(start, next, bins);
            for (int i = lo; i < hi; i++)
            {
                int b = BinOf(keys[i], min, shift);
                int pos = lo + next[b]++;
                tmpKeys[pos] = keys[i];
                tmpItems[pos] = items[i];
            }
            Array.Copy(tmpKeys, lo, keys, lo, n);
            Array.Copy(tmpItems, lo, items, lo, n);

            if (shift == 0) return; // в каждой корзине ключи совпадают — сортировать нечего

            for (int b = 0; b < bins; b++)
            {
                int s = lo + start[b], e = lo + start[b + 1];
                if (e - s > 1) SortRange(items, keys, tmpItems, tmpKeys, s, e);
            }
        }

        private static int BinOf(long key, long min, int shift)
            => (int)(unchecked((ulong)key - (ulong)min) >> shift);

        private static void InsertionSort<T>(T[] items, long[] keys, int lo, int hi)
        {
            for (int i = lo + 1; i < hi; i++)
            {
                long k = keys[i];
                T it = items[i];
                int j = i - 1;
                while (j >= lo && keys[j] > k)
                {
                    keys[j + 1] = keys[j];
                    items[j + 1] = items[j];
                    j--;
                }
                keys[j + 1] = k;
                items[j + 1] = it;
            }
        }
    }
}
