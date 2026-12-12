using System;
using System.Collections.Generic;
using System.Linq;
using Lab4.Sorting;
using Xunit;

namespace Lab4.Tests
{
    public class LibrarySortTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(10)]
        [InlineData(257)]
        [InlineData(2000)]
        public void SortsRandomIntArrays(int n)
        {
            var rnd = new Random(n + 1);
            int[] a = Enumerable.Range(0, n).Select(_ => rnd.Next(-500, 500)).ToArray();
            int[] expected = (int[])a.Clone();
            Array.Sort(expected);
            LibrarySort.Sort(a);
            Assert.Equal(expected, a);
        }

        [Fact]
        public void SortsAlreadySortedReverseAndEqualData()
        {
            int[] asc = Enumerable.Range(0, 100).ToArray();
            int[] desc = asc.Reverse().ToArray();
            int[] same = Enumerable.Repeat(7, 50).ToArray();
            LibrarySort.Sort(asc);
            LibrarySort.Sort(desc);
            LibrarySort.Sort(same);
            Assert.Equal(Enumerable.Range(0, 100), asc);
            Assert.Equal(Enumerable.Range(0, 100), desc);
            Assert.Equal(Enumerable.Repeat(7, 50), same);
        }

        [Fact]
        public void SortsListOfStrings()
        {
            var list = new List<string> { "pear", "apple", "fig", "banana", "cherry", "apple" };
            LibrarySort.Sort(list);
            Assert.Equal(new[] { "apple", "apple", "banana", "cherry", "fig", "pear" }, list);
        }

        [Fact]
        public void SortsWithComparison()
        {
            var list = new List<int> { 3, 1, 4, 1, 5, 9, 2, 6 };
            LibrarySort.Sort(list, (x, y) => y.CompareTo(x));
            Assert.Equal(new[] { 9, 6, 5, 4, 3, 2, 1, 1 }, list);
        }

        [Fact]
        public void SortsWithComparer()
        {
            var list = new List<string> { "b", "C", "a" };
            LibrarySort.Sort(list, StringComparer.OrdinalIgnoreCase);
            Assert.Equal(new[] { "a", "b", "C" }, list);
        }

        [Fact]
        public void IsStable()
        {
            var rnd = new Random(5);
            var items = Enumerable.Range(0, 500).Select(i => (Key: rnd.Next(0, 10), Order: i)).ToList();
            LibrarySort.Sort(items, Comparer<(int Key, int Order)>.Create((x, y) => x.Key.CompareTo(y.Key)));
            for (int i = 1; i < items.Count; i++)
            {
                Assert.True(items[i - 1].Key <= items[i].Key);
                if (items[i - 1].Key == items[i].Key) Assert.True(items[i - 1].Order < items[i].Order);
            }
        }

        [Fact]
        public void SortsCustomObjects()
        {
            var students = new[]
            {
                new Student(3, "Petrov", 4.5), new Student(1, "Sidorov", 3.9),
                new Student(2, "Ivanov", 4.8), new Student(4, "Ivanov", 4.1)
            };
            LibrarySort.Sort(students);
            Assert.Equal(new[] { 2, 4, 3, 1 }, students.Select(s => s.Id));
        }

        [Fact]
        public void ThrowsOnNullArguments()
        {
            Assert.Throws<ArgumentNullException>(() => LibrarySort.Sort<int>(null));
            Assert.Throws<ArgumentNullException>(() => LibrarySort.Sort(new List<int>(), (IComparer<int>)null));
            Assert.Throws<ArgumentNullException>(() => LibrarySort.Sort(new List<int>(), (Comparison<int>)null));
        }
    }

    public class SpreadsortTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(32)]
        [InlineData(33)]
        [InlineData(100)]
        [InlineData(5000)]
        public void SortsRandomIntsWithWideRange(int n)
        {
            var rnd = new Random(n + 7);
            int[] a = Enumerable.Range(0, n).Select(_ => rnd.Next(int.MinValue, int.MaxValue)).ToArray();
            int[] expected = (int[])a.Clone();
            Array.Sort(expected);
            Spreadsort.Sort(a);
            Assert.Equal(expected, a);
        }

        [Fact]
        public void SortsIntsWithNarrowRangeAndManyDuplicates()
        {
            var rnd = new Random(3);
            var list = Enumerable.Range(0, 1000).Select(_ => rnd.Next(0, 10)).ToList();
            var expected = list.OrderBy(x => x).ToList();
            Spreadsort.Sort(list);
            Assert.Equal(expected, list);
        }

        [Fact]
        public void AllEqualKeysStayUnchanged()
        {
            var list = Enumerable.Repeat(42, 100).ToList();
            Spreadsort.Sort(list);
            Assert.Equal(Enumerable.Repeat(42, 100), list);
        }

        [Fact]
        public void SortsLongsIncludingExtremes()
        {
            var rnd = new Random(11);
            var list = Enumerable.Range(0, 300).Select(_ => rnd.NextInt64(long.MinValue, long.MaxValue)).ToList();
            list.Add(long.MinValue);
            list.Add(long.MaxValue);
            list.Add(0);
            var expected = list.OrderBy(x => x).ToList();
            Spreadsort.Sort(list);
            Assert.Equal(expected, list);
        }

        [Fact]
        public void SortsDoublesWithNegativesAndInfinities()
        {
            var rnd = new Random(13);
            var list = Enumerable.Range(0, 500).Select(_ => (rnd.NextDouble() - 0.5) * 1e6).ToList();
            list.Add(double.NegativeInfinity);
            list.Add(double.PositiveInfinity);
            list.Add(1.5);
            list.Add(1.5);
            var expected = list.OrderBy(x => x).ToList();
            Spreadsort.Sort(list);
            Assert.Equal(expected, list);
        }

        [Fact]
        public void SortsSkewedDataWithHugeOutlier()
        {
            var rnd = new Random(17);
            var list = Enumerable.Range(0, 200).Select(_ => (long)rnd.Next(0, 50)).ToList();
            list.Add(long.MaxValue);
            var expected = list.OrderBy(x => x).ToList();
            Spreadsort.Sort(list);
            Assert.Equal(expected, list);
        }

        [Fact]
        public void SortsCustomObjectsByKey()
        {
            var rnd = new Random(19);
            var students = Enumerable.Range(0, 200).Select(i => new Student(rnd.Next(0, 100000), "S" + i, 4.0)).ToArray();
            var expected = students.OrderBy(s => s.Id).ToList();
            Spreadsort.Sort(students, s => s.Id);
            Assert.Equal(expected, students);
        }

        [Fact]
        public void IsStableForEqualKeys()
        {
            var rnd = new Random(23);
            var items = Enumerable.Range(0, 400).Select(i => (Key: rnd.Next(0, 20), Order: i)).ToList();
            Spreadsort.Sort(items, t => t.Key);
            for (int i = 1; i < items.Count; i++)
            {
                Assert.True(items[i - 1].Key <= items[i].Key);
                if (items[i - 1].Key == items[i].Key) Assert.True(items[i - 1].Order < items[i].Order);
            }
        }

        [Fact]
        public void ThrowsOnNullArguments()
        {
            Assert.Throws<ArgumentNullException>(() => Spreadsort.Sort<string>(null, s => s.Length));
            Assert.Throws<ArgumentNullException>(() => Spreadsort.Sort(new List<string>(), null));
            Assert.Throws<ArgumentNullException>(() => Spreadsort.Sort((IList<int>)null));
        }
    }

    public class StudentTests
    {
        [Fact]
        public void EqualityHashAndToString()
        {
            var a = new Student(1, "Ivanov", 4.5);
            var b = new Student(1, "Ivanov", 4.5);
            Assert.True(a.Equals(b));
            Assert.True(a.Equals((object)b));
            Assert.False(a.Equals((Student)null));
            Assert.False(a.Equals("x"));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
            Assert.Equal("#1 Ivanov (4.50)", a.ToString());
        }

        [Fact]
        public void ComparesByNameThenId()
        {
            var a = new Student(1, "A", 1);
            var b = new Student(2, "A", 1);
            var c = new Student(0, "B", 1);
            Assert.True(a.CompareTo(b) < 0);
            Assert.True(b.CompareTo(c) < 0);
            Assert.Equal(1, a.CompareTo(null));
        }
    }
}
