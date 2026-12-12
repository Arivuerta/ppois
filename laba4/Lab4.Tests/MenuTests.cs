using System;
using System.IO;
using Lab4.Cli;
using Xunit;

namespace Lab4.Tests
{
    public class MenuTests
    {
        private static string Run(params string[] lines)
        {
            var input = new StringReader(string.Join("\n", lines) + "\n");
            var output = new StringWriter();
            new ConsoleMenu(input, output).Run();
            return output.ToString();
        }

        [Fact]
        public void ConstructorValidatesArguments()
        {
            Assert.Throws<ArgumentNullException>(() => new ConsoleMenu(null, new StringWriter()));
            Assert.Throws<ArgumentNullException>(() => new ConsoleMenu(new StringReader(""), null));
        }

        [Fact]
        public void ExitsOnZeroAndOnEndOfInput()
        {
            Assert.Contains("Лабораторная работа", Run("0"));
            Assert.Contains("Выход", Run());
        }

        [Fact]
        public void UnknownMainItemIsReported()
        {
            Assert.Contains("Неизвестный пункт", Run("77", "0"));
        }

        [Fact]
        public void SortingDemoSortsUserInput()
        {
            string o = Run("1", "7 -2 5 5 0 100000", "0");
            Assert.Contains("LibrarySort", o);
            Assert.Contains("Spreadsort", o);
            Assert.Contains("-2, 0, 5, 5, 7, 100000", o);
            Assert.DoesNotContain("ОШИБКА", o);
        }

        [Fact]
        public void SortingDemoWithoutUserInputAndWithBadInput()
        {
            Assert.DoesNotContain("ОШИБКА", Run("1", "", "0"));
            Assert.Contains("Ошибка", Run("1", "1 two 3", "0"));
        }

        [Fact]
        public void GraphMenuFullScenario()
        {
            string o = Run(
                "2",
                "1", "a", "1", "b", "1", "c",         // три вершины
                "2", "0", "1", "2", "1", "2",         // рёбра a-b, b-c
                "5",                                   // показать
                "6", "1",                              // степень вершины b
                "7", "0", "1",                         // степень ребра a-b
                "8", "1",                              // итераторы вокруг b
                "13", "a", "13", "zzz",                // поиск вершины
                "14", "0", "1", "14", "0", "2",        // проверка рёбер
                "11",                                  // копирование и сравнение
                "9", "0",                              // удалить a по итератору
                "10", "0",                             // удалить ребро b-c по итератору
                "3", "0",                              // удалить вершину b
                "4", "0", "1",                         // ошибка: нет вершины с номером 1
                "12",                                  // очистить
                "8",                                   // итераторы пустого графа
                "99", "x",                             // неизвестные пункты
                "0", "0");
            Assert.Contains("V: {a, b, c}; E: {(a, b), (b, c)}", o);
            Assert.Contains("Степень вершины: 2", o);
            Assert.Contains("Степень ребра: 1", o);
            Assert.Contains("Вершина есть.", o);
            Assert.Contains("Вершины нет.", o);
            Assert.Contains("Ребро есть.", o);
            Assert.Contains("Ребра нет.", o);
            Assert.Contains("copy == graph: True", o);
            Assert.Contains("Ошибка", o);
            Assert.Contains("Граф очищен.", o);
            Assert.Contains("Неизвестный пункт", o);
        }

        [Fact]
        public void GraphMenuReportsErrors()
        {
            // граф пуст, поэтому каждое действие заканчивается ошибкой после чтения первого аргумента
            string o = Run("2",
                "2", "0",      // добавить ребро: нет вершины 0
                "2", "x",      // нечисловой ввод
                "3", "5",      // удалить несуществующую вершину
                "10", "0",     // удалить несуществующее ребро по итератору
                "9", "-1",     // отрицательный номер вершины
                "10", "-1",    // отрицательный номер ребра
                "7", "0",      // степень ребра в пустом графе
                "0", "0");
            Assert.Equal(7, o.Split(new[] { "Ошибка" }, StringSplitOptions.None).Length - 1);
        }

        [Fact]
        public void GraphMenuEdgeCasesWithFewVertices()
        {
            string o = Run("2",
                "1", "p", "1", "q", "1", "r",
                "2", "0", "1",
                "7", "0", "2",           // ребра p-r нет -> ошибка
                "9", "2",                // удалить последнюю вершину — следующей нет
                "10", "0",               // удалить единственное ребро — следующего нет
                "0", "0");
            Assert.Contains("Ребро не найдено", o);
            Assert.Contains("следующей вершины нет", o);
            Assert.Contains("следующего ребра нет", o);
        }

        [Fact]
        public void GraphMenuRemovalReportsNextElement()
        {
            string o = Run("2",
                "1", "p", "1", "q",
                "2", "0", "1",
                "9", "0",                // следующая вершина: q
                "0", "0");
            Assert.Contains("следующая вершина: q", o);
        }

        [Fact]
        public void GraphMenuShowsNextEdge()
        {
            string o = Run("2",
                "1", "p", "1", "q", "1", "r",
                "2", "0", "1", "2", "1", "2",
                "10", "0",
                "0", "0");
            Assert.Contains("следующее ребро: (q, r)", o);
        }
    }
}
