using System;
using System.Collections.Generic;

namespace Lab4.Sorting
{
    /// <summary>
    /// Library sort (gapped insertion sort, Bender–Farach-Colton–Mosteiro).
    /// Идея: сортировка вставками, но в массиве специально оставлены "пустые места" (gaps),
    /// поэтому при вставке обычно сдвигается лишь несколько соседних элементов, а не весь хвост.
    /// Элементы вставляются раундами: в раунде вставляется столько элементов, сколько уже размещено,
    /// после чего массив "перебалансируется" (элементы равномерно разносятся, снова появляются пропуски).
    /// Поиск места — бинарный по занятым ячейкам. Сортировка устойчивая. Память O(n).
    /// Работает с массивами и List&lt;T&gt; (оба реализуют IList&lt;T&gt;) для любого T.
    /// </summary>
    public static class LibrarySort
    {
        public static void Sort<T>(IList<T> list) => Sort(list, Comparer<T>.Default);

        public static void Sort<T>(IList<T> list, Comparison<T> comparison)
        {
            if (comparison == null) throw new ArgumentNullException(nameof(comparison));
            Sort(list, Comparer<T>.Create(comparison));
        }

        public static void Sort<T>(IList<T> list, IComparer<T> comparer)
        {
            if (list == null) throw new ArgumentNullException(nameof(list));
            if (comparer == null) throw new ArgumentNullException(nameof(comparer));
            int n = list.Count;
            if (n < 2) return;

            var src = new T[n];
            for (int i = 0; i < n; i++) src[i] = list[i];

            var lib = new T[2 * n];      // "библиотека" с пропусками, ёмкость (1 + ε)·n при ε = 1
            var occ = new bool[2 * n];   // занята ли ячейка

            lib[0] = src[0];
            occ[0] = true;
            int placed = 1;  // сколько элементов уже размещено
            int oldLen = 1;  // длина активной части библиотеки в предыдущем раунде

            while (placed < n)
            {
                int len = 2 * placed;                       // новая активная длина
                Rebalance(lib, occ, placed, oldLen, len);
                int batch = Math.Min(placed, n - placed);   // размер раунда
                for (int k = 0; k < batch; k++)
                    Insert(lib, occ, len, src[placed + k], comparer);
                placed += batch;
                oldLen = len;
            }

            int w = 0;
            for (int i = 0; i < oldLen; i++)
                if (occ[i]) list[w++] = lib[i];
        }

        /// <summary>Уплотняет элементы, затем размещает i-й элемент в ячейке 2i (между элементами — пропуски).</summary>
        private static void Rebalance<T>(T[] lib, bool[] occ, int count, int oldLen, int newLen)
        {
            int w = 0;
            for (int i = 0; i < oldLen; i++)
                if (occ[i]) lib[w++] = lib[i];          // w <= i, чужие данные не затираются

            Array.Clear(occ, 0, newLen);
            for (int i = count - 1; i >= 0; i--)        // справа налево: 2i >= i
            {
                lib[2 * i] = lib[i];
                occ[2 * i] = true;
            }
        }

        private static void Insert<T>(T[] lib, bool[] occ, int len, T x, IComparer<T> cmp)
        {
            // Бинарный поиск по занятым ячейкам. Инвариант: все занятые ячейки левее lo содержат элементы <= x,
            // все занятые ячейки с индексом >= hi — элементы > x (так вставка получается устойчивой).
            int lo = 0, hi = len;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                int j = mid;
                while (j < hi && !occ[j]) j++;           // ближайшая занятая ячейка не левее mid
                if (j == hi) hi = mid;
                else if (cmp.Compare(lib[j], x) <= 0) lo = j + 1;
                else hi = mid;
            }

            int p = lo;                                  // x должен встать перед первым занятым элементом >= p
            if (p < len && !occ[p])
            {
                lib[p] = x;
                occ[p] = true;
                return;
            }

            // Ищем ближайший пропуск справа от p и сдвигаем блок вправо.
            int g = p;
            while (g < len && occ[g]) g++;
            if (g < len)
            {
                for (int i = g; i > p; i--) lib[i] = lib[i - 1];
                lib[p] = x;
                occ[g] = true;
                return;
            }

            // Справа пропусков нет — ищем слева и сдвигаем блок влево, x встаёт в ячейку p - 1.
            g = p - 1;
            while (g >= 0 && occ[g]) g--;
            if (g < 0) throw new InvalidOperationException("Внутренняя ошибка: в библиотеке нет свободных ячеек.");
            for (int i = g; i < p - 1; i++) lib[i] = lib[i + 1];
            lib[p - 1] = x;
            occ[g] = true;
        }
    }
}

