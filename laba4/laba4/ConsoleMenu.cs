using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Lab4.Containers;
using Lab4.Sorting;


namespace Lab4.Cli
{
    /// <summary>
    /// Консольное меню. Ввод/вывод передаются в конструктор (TextReader/TextWriter),
    /// поэтому меню можно запускать из unit-тестов со скриптом ввода.
    /// Конец ввода (EOF) завершает текущее меню.
    /// </summary>
    public sealed class ConsoleMenu
    {
        private readonly TextReader _in;
        private readonly TextWriter _out;
        private readonly Graph<string> _graph = new Graph<string>();

        public ConsoleMenu(TextReader input, TextWriter output)
        {
            _in = input ?? throw new ArgumentNullException(nameof(input));
            _out = output ?? throw new ArgumentNullException(nameof(output));
        }

        public void Run()
        {
            while (true)
            {
                _out.WriteLine();
                _out.WriteLine("=== Лабораторная работа №4, вариант 9 ===");
                _out.WriteLine("1. Сортировки (Library sort, Spreadsort)");
                _out.WriteLine("2. Граф (ортогональный список смежности)");
                _out.WriteLine("0. Выход");
                string choice = Prompt("Выбор");
                if (choice == null || choice == "0") return;
                switch (choice)
                {
                    case "1": Safe(SortingDemo); break;
                    case "2": GraphMenu(); break;
                    default: _out.WriteLine("Неизвестный пункт меню."); break;
                }
            }
        }

        // ------------------------------------------------------------ вспомогательное

        private string Prompt(string text)
        {
            _out.Write(text + "> ");
            string s = _in.ReadLine();
            return s?.Trim();
        }

        private int ReadInt(string text)
        {
            string s = Prompt(text);
            if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                throw new FormatException("Ожидалось целое число.");
            return value;
        }

        private void Safe(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException
                                       || ex is FormatException || ex is OverflowException)
            {
                _out.WriteLine("Ошибка: " + ex.Message);
            }
        }

        private static string Join<TItem>(IEnumerable<TItem> items)
            => string.Join(", ", items.Select(x => Convert.ToString(x, CultureInfo.InvariantCulture)));

        // ------------------------------------------------------------ сортировки

        private void SortingDemo()
        {
            ShowIntSort("Массив int[]", new[] { 5, -3, 9, 0, 2, 2, -8, 7 });

            string line = Prompt("Введите целые числа через пробел (Enter — пропустить)");
            if (!string.IsNullOrWhiteSpace(line))
            {
                int[] user = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                 .Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();
                ShowIntSort("Ваши числа", user);
            }

            var doubles = new List<double> { 3.5, -1.25, 9, 0.5, 2.75, -8, 3.5 };
            var d1 = new List<double>(doubles);
            var d2 = new List<double>(doubles);
            var dStd = new List<double>(doubles);
            LibrarySort.Sort(d1);
            Spreadsort.Sort(d2);
            dStd.Sort();
            _out.WriteLine("List<double>: " + Join(doubles));
            _out.WriteLine("  LibrarySort: " + Join(d1) + Mark(d1.SequenceEqual(dStd)));
            _out.WriteLine("  Spreadsort:  " + Join(d2) + Mark(d2.SequenceEqual(dStd)));

            var students = new List<Student>
            {
                new Student(3, "Petrov", 4.5), new Student(1, "Sidorov", 3.9),
                new Student(2, "Ivanov", 4.8), new Student(4, "Ivanov", 4.1)
            };
            var byName = new List<Student>(students);
            var byId = new List<Student>(students);
            LibrarySort.Sort(byName);                      // IComparable<Student>: имя, затем номер
            Spreadsort.Sort(byId, s => s.Id);              // ключ — номер студента
            _out.WriteLine("List<Student>: " + Join(students));
            _out.WriteLine("  LibrarySort (по имени): " + Join(byName)
                           + Mark(byName.SequenceEqual(students.OrderBy(s => s))));
            _out.WriteLine("  Spreadsort (по Id):     " + Join(byId)
                           + Mark(byId.SequenceEqual(students.OrderBy(s => s.Id))));
        }

        private void ShowIntSort(string title, IList<int> data)
        {
            int[] a = data.ToArray();          // массив
            List<int> b = data.ToList();       // List<T>
            List<int> std = data.ToList();
            LibrarySort.Sort(a);
            Spreadsort.Sort(b);
            std.Sort();
            _out.WriteLine(title + ": " + Join(data));
            _out.WriteLine("  LibrarySort: " + Join(a) + Mark(a.SequenceEqual(std)));
            _out.WriteLine("  Spreadsort:  " + Join(b) + Mark(b.SequenceEqual(std)));
        }

        private static string Mark(bool ok) => ok ? "  [совпадает со стандартной]" : "  [ОШИБКА]";

        // ------------------------------------------------------------ граф

        private void GraphMenu()
        {
            while (true)
            {
                _out.WriteLine();
                _out.WriteLine("--- Граф ---");
                _out.WriteLine(" 1. Добавить вершину          8. Обходы итераторами");
                _out.WriteLine(" 2. Добавить ребро            9. Удалить вершину по итератору");
                _out.WriteLine(" 3. Удалить вершину          10. Удалить ребро по итератору");
                _out.WriteLine(" 4. Удалить ребро            11. Копирование и сравнение");
                _out.WriteLine(" 5. Показать граф            12. Очистить граф");
                _out.WriteLine(" 6. Степень вершины          13. Есть ли вершина (по значению)");
                _out.WriteLine(" 7. Степень ребра            14. Есть ли ребро");
                _out.WriteLine(" 0. Назад");
                string choice = Prompt("Выбор");
                if (choice == null || choice == "0") return;
                Safe(() =>
                {
                    if (!GraphAction(choice)) _out.WriteLine("Неизвестный пункт меню.");
                });
            }
        }

        private bool GraphAction(string choice)
        {
            switch (choice)
            {
                case "1":
                    _graph.AddVertex(Prompt("Значение вершины") ?? "");
                    break;
                case "2":
                    _graph.AddEdge(VertexAt(ReadInt("Номер 1-й вершины")), VertexAt(ReadInt("Номер 2-й вершины")));
                    break;
                case "3":
                    _graph.RemoveVertex(VertexAt(ReadInt("Номер вершины")));
                    break;
                case "4":
                    _graph.RemoveEdge(VertexAt(ReadInt("Номер 1-й вершины")), VertexAt(ReadInt("Номер 2-й вершины")));
                    break;
                case "5":
                    ShowGraph();
                    break;
                case "6":
                    _out.WriteLine("Степень вершины: " + _graph.Degree(VertexAt(ReadInt("Номер вершины"))));
                    break;
                case "7":
                    {
                        var a = VertexAt(ReadInt("Номер 1-й вершины"));
                        var b = VertexAt(ReadInt("Номер 2-й вершины"));
                        Graph<string>.Edge e = _graph.FindEdge(a, b)
                                               ?? throw new InvalidOperationException("Ребро не найдено.");
                        _out.WriteLine("Степень ребра: " + _graph.EdgeDegree(e));
                        break;
                    }
                case "8":
                    ShowIterators();
                    break;
                case "9":
                    {
                        Graph<string>.VertexIterator it = VertexIteratorAt(ReadInt("Номер вершины"));
                        Graph<string>.VertexIterator next = _graph.RemoveVertex(it);
                        _out.WriteLine(next.IsEnd ? "Удалено; следующей вершины нет." : "Удалено; следующая вершина: " + next.Current);
                        break;
                    }
                case "10":
                    {
                        Graph<string>.EdgeIterator it = EdgeIteratorAt(ReadInt("Номер ребра"));
                        Graph<string>.EdgeIterator next = _graph.RemoveEdge(it);
                        _out.WriteLine(next.IsEnd ? "Удалено; следующего ребра нет." : "Удалено; следующее ребро: " + next.Current);
                        break;
                    }
                case "11":
                    CopyAndCompare();
                    break;
                case "12":
                    _graph.Clear();
                    _out.WriteLine("Граф очищен.");
                    break;
                case "13":
                    {
                        string value = Prompt("Значение");
                        Graph<string>.Vertex v = _graph.FindVertex(value ?? "");
                        _out.WriteLine(v != null ? "Вершина есть." : "Вершины нет.");
                        break;
                    }
                case "14":
                    {
                        var a = VertexAt(ReadInt("Номер 1-й вершины"));
                        var b = VertexAt(ReadInt("Номер 2-й вершины"));
                        _out.WriteLine(_graph.ContainsEdge(a, b) ? "Ребро есть." : "Ребра нет.");
                        break;
                    }
                default:
                    return false;
            }
            return true;
        }

        private Graph<string>.VertexIterator VertexIteratorAt(int index)
        {
            if (index < 0) throw new ArgumentException("Нет вершины с таким номером.");
            Graph<string>.VertexIterator it = _graph.VertexBegin();
            for (int i = 0; i < index && !it.IsEnd; i++) it.MoveNext();
            if (it.IsEnd) throw new ArgumentException("Нет вершины с таким номером.");
            return it;
        }

        private Graph<string>.EdgeIterator EdgeIteratorAt(int index)
        {
            if (index < 0) throw new ArgumentException("Нет ребра с таким номером.");
            Graph<string>.EdgeIterator it = _graph.EdgeBegin();
            for (int i = 0; i < index && !it.IsEnd; i++) it.MoveNext();
            if (it.IsEnd) throw new ArgumentException("Нет ребра с таким номером.");
            return it;
        }

        private Graph<string>.Vertex VertexAt(int index) => VertexIteratorAt(index).Current;

        private void ShowGraph()
        {
            _out.WriteLine(_graph.ToString());
            _out.WriteLine("Вершин: " + _graph.VertexCount + ", рёбер: " + _graph.EdgeCount);
            int i = 0;
            IteratorAlgorithms.ForEach<Graph<string>.Vertex>(_graph.VertexBegin(),
                v => _out.WriteLine("  [" + i++ + "] " + v + ", степень " + _graph.Degree(v)));
        }

        private void ShowIterators()
        {
            Seq("Вершины, прямой", _graph.VertexBegin());
            Seq("Вершины, обратный", _graph.VertexRBegin());
            Seq("Вершины, const", _graph.VertexCBegin());
            Seq("Вершины, const обратный", _graph.VertexCRBegin());
            Seq("Рёбра, прямой", _graph.EdgeBegin());
            Seq("Рёбра, обратный", _graph.EdgeRBegin());
            Seq("Рёбра, const", _graph.EdgeCBegin());
            Seq("Рёбра, const обратный", _graph.EdgeCRBegin());
            if (_graph.IsEmpty()) return;

            Graph<string>.Vertex v = VertexAt(ReadInt("Номер вершины для обхода инцидентных рёбер и соседей"));
            Seq("Инцидентные рёбра, прямой", _graph.IncidentEdgeBegin(v));
            Seq("Инцидентные рёбра, обратный", _graph.IncidentEdgeRBegin(v));
            Seq("Инцидентные рёбра, const", _graph.IncidentEdgeCBegin(v));
            Seq("Инцидентные рёбра, const обратный", _graph.IncidentEdgeCRBegin(v));
            Seq("Смежные вершины, прямой", _graph.AdjacentVertexBegin(v));
            Seq("Смежные вершины, обратный", _graph.AdjacentVertexRBegin(v));
            Seq("Смежные вершины, const", _graph.AdjacentVertexCBegin(v));
            Seq("Смежные вершины, const обратный", _graph.AdjacentVertexCRBegin(v));
        }

        private void Seq<TItem>(string title, IBidirectionalIterator<TItem> it)
        {
            _out.WriteLine(title + ": [" + string.Join(", ", IteratorAlgorithms.ToSequence(it).Select(x => x.ToString())) + "]");
        }

        private void CopyAndCompare()
        {
            var copy = new Graph<string>(_graph);                // конструктор копирования
            var assigned = new Graph<string>();
            assigned.CopyFrom(_graph);                           // присваивание копированием
            _out.WriteLine("copy == graph: " + (copy == _graph) + "; assigned == graph: " + (assigned == _graph));
            copy.AddVertex("extra");
            _out.WriteLine("После добавления вершины в копию: copy != graph: " + (copy != _graph)
                           + "; copy > graph: " + (copy > _graph) + "; copy <= graph: " + (copy <= _graph));
        }
    }
}

