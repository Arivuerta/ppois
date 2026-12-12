using System;
using System.Collections.Generic;
using System.Text;

namespace Lab4.Containers
{
    /// <summary>
    /// Неориентированный граф (без петель и кратных рёбер), хранящий значение типа T в каждой вершине.
    /// Внутреннее представление — ортогональный список смежности:
    ///  * вершины образуют двусвязный список;
    ///  * каждое ребро — ОДИН узел, одновременно входящий в двусвязные списки инцидентных рёбер
    ///    обоих своих концов (отсюда "ортогональность": узел ребра лежит на пересечении двух списков);
    ///  * все рёбра дополнительно связаны в общий двусвязный список (для итерации по всем рёбрам).
    /// Наружу представление не раскрывается: только методы и итераторы.
    /// </summary>
    public sealed class Graph<T> : IEquatable<Graph<T>>, IComparable<Graph<T>>
    {
        // ---------------------------------------------------------------- узлы

        /// <summary>Вершина графа (дескриптор). Значение можно менять, структуру графа — только через Graph.</summary>
        public sealed class Vertex : IVertexView<T>
        {
            internal Graph<T> Owner;
            internal Vertex Prev, Next;        // общий список вершин
            internal Edge IncFirst, IncLast;   // список инцидентных рёбер
            internal int Degree;
            internal bool Removed;

            internal Vertex(Graph<T> owner, T value)
            {
                Owner = owner;
                Value = value;
            }

            public T Value { get; set; }
            public bool IsRemoved => Removed;
            public override string ToString() => Value == null ? "null" : Value.ToString();
        }

        /// <summary>Ребро графа (дескриптор).</summary>
        public sealed class Edge : IEdgeView<T>
        {
            internal Vertex A, B;
            internal Edge GPrev, GNext;                 // общий список рёбер
            internal Edge PrevA, NextA, PrevB, NextB;   // списки инцидентных рёбер вершин A и B
            internal bool Removed;

            internal Edge(Vertex a, Vertex b)
            {
                A = a;
                B = b;
            }

            public Vertex First => A;
            public Vertex Second => B;
            public bool IsRemoved => Removed;
            IVertexView<T> IEdgeView<T>.First => A;
            IVertexView<T> IEdgeView<T>.Second => B;

            internal Vertex Other(Vertex v) => ReferenceEquals(v, A) ? B : A;
            internal Edge NextOf(Vertex v) => ReferenceEquals(v, A) ? NextA : NextB;
            internal Edge PrevOf(Vertex v) => ReferenceEquals(v, A) ? PrevA : PrevB;

            internal void SetNext(Vertex v, Edge e)
            {
                if (ReferenceEquals(v, A)) NextA = e; else NextB = e;
            }

            internal void SetPrev(Vertex v, Edge e)
            {
                if (ReferenceEquals(v, A)) PrevA = e; else PrevB = e;
            }

            public override string ToString() => "(" + A + ", " + B + ")";
        }

        // ---------------------------------------------------------------- итераторы

        /// <summary>Базовый класс итераторов по узлам (позиция null == конец).</summary>
        public abstract class IteratorBase<TNode, TItem> : IBidirectionalIterator<TItem> where TNode : class
        {
            protected readonly Graph<T> G;
            protected TNode Node;

            protected IteratorBase(Graph<T> g, TNode node)
            {
                G = g;
                Node = node;
            }

            protected abstract TNode LastNode();
            protected abstract TNode NextNode(TNode n);
            protected abstract TNode PrevNode(TNode n);
            protected abstract TItem ToItem(TNode n);
            protected abstract bool IsRemoved(TNode n);

            /// <summary>Объект, задающий "диапазон" итератора (граф или вершина) — нужен для сравнения итераторов.</summary>
            protected virtual object Owner => G;

            internal Graph<T> Host => G;

            public bool IsEnd => Node == null;

            public TItem Current
            {
                get
                {
                    Check();
                    return ToItem(Node);
                }
            }

            public bool MoveNext()
            {
                if (Node == null) return false;
                Check();
                Node = NextNode(Node);
                return Node != null;
            }

            public bool MovePrevious()
            {
                if (Node == null)
                {
                    Node = LastNode();
                    return Node != null;
                }
                Check();
                TNode p = PrevNode(Node);
                if (p == null) return false;
                Node = p;
                return true;
            }

            private void Check()
            {
                if (Node == null) throw new InvalidOperationException("Итератор находится за пределами контейнера.");
                if (IsRemoved(Node)) throw new InvalidOperationException("Элемент, на который указывал итератор, удалён.");
            }

            public override bool Equals(object obj)
            {
                var o = obj as IteratorBase<TNode, TItem>;
                return o != null && o.GetType() == GetType()
                       && ReferenceEquals(Owner, o.Owner) && ReferenceEquals(Node, o.Node);
            }

            public override int GetHashCode() => Node == null ? 0 : Node.GetHashCode();

            public static bool operator ==(IteratorBase<TNode, TItem> a, IteratorBase<TNode, TItem> b)
                => ReferenceEquals(a, null) ? ReferenceEquals(b, null) : a.Equals(b);

            public static bool operator !=(IteratorBase<TNode, TItem> a, IteratorBase<TNode, TItem> b) => !(a == b);
        }

        /// <summary>Итератор по вершинам.</summary>
        public sealed class VertexIterator : IteratorBase<Vertex, Vertex>
        {
            internal VertexIterator(Graph<T> g, Vertex node) : base(g, node) { }
            internal Vertex NodeInternal => Node;
            protected override Vertex LastNode() => G._vLast;
            protected override Vertex NextNode(Vertex n) => n.Next;
            protected override Vertex PrevNode(Vertex n) => n.Prev;
            protected override Vertex ToItem(Vertex n) => n;
            protected override bool IsRemoved(Vertex n) => n.Removed;
        }

        /// <summary>Итератор по всем рёбрам.</summary>
        public sealed class EdgeIterator : IteratorBase<Edge, Edge>
        {
            internal EdgeIterator(Graph<T> g, Edge node) : base(g, node) { }
            internal Edge NodeInternal => Node;
            protected override Edge LastNode() => G._eLast;
            protected override Edge NextNode(Edge n) => n.GNext;
            protected override Edge PrevNode(Edge n) => n.GPrev;
            protected override Edge ToItem(Edge n) => n;
            protected override bool IsRemoved(Edge n) => n.Removed;
        }

        /// <summary>Итератор по рёбрам, инцидентным вершине.</summary>
        public sealed class IncidentEdgeIterator : IteratorBase<Edge, Edge>
        {
            private readonly Vertex _v;
            internal IncidentEdgeIterator(Graph<T> g, Vertex v, Edge node) : base(g, node) { _v = v; }
            protected override object Owner => _v;
            protected override Edge LastNode() => _v.IncLast;
            protected override Edge NextNode(Edge n) => n.NextOf(_v);
            protected override Edge PrevNode(Edge n) => n.PrevOf(_v);
            protected override Edge ToItem(Edge n) => n;
            protected override bool IsRemoved(Edge n) => n.Removed;
        }

        /// <summary>Итератор по вершинам, смежным данной вершине.</summary>
        public sealed class AdjacentVertexIterator : IteratorBase<Edge, Vertex>
        {
            private readonly Vertex _v;
            internal AdjacentVertexIterator(Graph<T> g, Vertex v, Edge node) : base(g, node) { _v = v; }
            protected override object Owner => _v;
            protected override Edge LastNode() => _v.IncLast;
            protected override Edge NextNode(Edge n) => n.NextOf(_v);
            protected override Edge PrevNode(Edge n) => n.PrevOf(_v);
            protected override Vertex ToItem(Edge n) => n.Other(_v);
            protected override bool IsRemoved(Edge n) => n.Removed;
        }

        // ---------------------------------------------------------------- поля и конструкторы

        private Vertex _vFirst, _vLast;
        private Edge _eFirst, _eLast;
        private int _vCount, _eCount;

        /// <summary>Создаёт пустой граф.</summary>
        public Graph() { }

        /// <summary>Конструктор копирования: глубокая копия структуры, значения вершин копируются присваиванием.</summary>
        public Graph(Graph<T> other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            CopyContent(other);
        }

        /// <summary>Присваивание копированием (в C# оператор = перегрузить нельзя).</summary>
        public void CopyFrom(Graph<T> other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            if (ReferenceEquals(this, other)) return;
            Clear();
            CopyContent(other);
        }

        private void CopyContent(Graph<T> other)
        {
            var map = new Dictionary<Vertex, Vertex>();
            for (Vertex v = other._vFirst; v != null; v = v.Next) map[v] = AddVertex(v.Value);
            for (Edge e = other._eFirst; e != null; e = e.GNext) AddEdge(map[e.A], map[e.B]);
        }

        // ---------------------------------------------------------------- размеры

        public int VertexCount => _vCount;
        public int EdgeCount => _eCount;
        public bool IsEmpty() => _vCount == 0;

        /// <summary>Удаляет всё содержимое; все ранее выданные дескрипторы становятся недействительными.</summary>
        public void Clear()
        {
            for (Vertex v = _vFirst; v != null; v = v.Next) v.Removed = true;
            for (Edge e = _eFirst; e != null; e = e.GNext) e.Removed = true;
            _vFirst = _vLast = null;
            _eFirst = _eLast = null;
            _vCount = _eCount = 0;
        }

        // ---------------------------------------------------------------- проверки присутствия

        public bool ContainsVertex(Vertex v) => v != null && ReferenceEquals(v.Owner, this) && !v.Removed;

        public bool ContainsEdge(Edge e) => e != null && !e.Removed && ReferenceEquals(e.A.Owner, this);

        public bool ContainsEdge(Vertex a, Vertex b) => FindEdge(a, b) != null;

        /// <summary>Первая вершина с данным значением (по EqualityComparer) или null.</summary>
        public Vertex FindVertex(T value)
        {
            EqualityComparer<T> cmp = EqualityComparer<T>.Default;
            for (Vertex v = _vFirst; v != null; v = v.Next)
                if (cmp.Equals(v.Value, value)) return v;
            return null;
        }

        /// <summary>Ребро между a и b (порядок не важен) или null. Сложность O(min(deg a, deg b)).</summary>
        public Edge FindEdge(Vertex a, Vertex b)
        {
            if (!ContainsVertex(a) || !ContainsVertex(b) || ReferenceEquals(a, b)) return null;
            Vertex small = a.Degree <= b.Degree ? a : b;
            Vertex other = ReferenceEquals(small, a) ? b : a;
            for (Edge e = small.IncFirst; e != null; e = e.NextOf(small))
                if (ReferenceEquals(e.Other(small), other)) return e;
            return null;
        }

        // ---------------------------------------------------------------- степени

        /// <summary>Степень вершины — число инцидентных рёбер.</summary>
        public int Degree(Vertex v)
        {
            CheckVertex(v, nameof(v));
            return v.Degree;
        }

        /// <summary>Степень ребра — число рёбер, имеющих с ним общий конец: deg(a) + deg(b) - 2.</summary>
        public int EdgeDegree(Edge e)
        {
            CheckEdge(e, nameof(e));
            return e.A.Degree + e.B.Degree - 2;
        }

        // ---------------------------------------------------------------- добавление

        public Vertex AddVertex(T value)
        {
            var v = new Vertex(this, value);
            v.Prev = _vLast;
            if (_vLast != null) _vLast.Next = v; else _vFirst = v;
            _vLast = v;
            _vCount++;
            return v;
        }

        /// <summary>Добавляет ребро. Петли и повторное добавление существующего ребра — ошибка.</summary>
        public Edge AddEdge(Vertex a, Vertex b)
        {
            CheckVertex(a, nameof(a));
            CheckVertex(b, nameof(b));
            if (ReferenceEquals(a, b)) throw new ArgumentException("Петли не поддерживаются.", nameof(b));
            if (FindEdge(a, b) != null) throw new InvalidOperationException("Такое ребро уже существует.");
            var e = new Edge(a, b);
            LinkIncident(a, e);
            LinkIncident(b, e);
            e.GPrev = _eLast;
            if (_eLast != null) _eLast.GNext = e; else _eFirst = e;
            _eLast = e;
            _eCount++;
            return e;
        }

        // ---------------------------------------------------------------- удаление

        public void RemoveVertex(Vertex v)
        {
            CheckVertex(v, nameof(v));
            RemoveVertexCore(v);
        }

        /// <summary>Удаляет вершину по итератору, возвращает итератор на следующую вершину.</summary>
        public VertexIterator RemoveVertex(VertexIterator it)
        {
            if (it is null) throw new ArgumentNullException(nameof(it));
            if (!ReferenceEquals(it.Host, this)) throw new ArgumentException("Итератор принадлежит другому графу.", nameof(it));
            Vertex v = it.NodeInternal;
            if (v == null) throw new InvalidOperationException("Нельзя удалить элемент по итератору конца.");
            if (v.Removed) throw new InvalidOperationException("Вершина уже удалена.");
            Vertex next = v.Next;
            RemoveVertexCore(v);
            return new VertexIterator(this, next);
        }

        public void RemoveEdge(Vertex a, Vertex b)
        {
            CheckVertex(a, nameof(a));
            CheckVertex(b, nameof(b));
            Edge e = FindEdge(a, b);
            if (e == null) throw new InvalidOperationException("Ребро не найдено.");
            RemoveEdgeCore(e);
        }

        public void RemoveEdge(Edge e)
        {
            CheckEdge(e, nameof(e));
            RemoveEdgeCore(e);
        }

        /// <summary>Удаляет ребро по итератору, возвращает итератор на следующее ребро.</summary>
        public EdgeIterator RemoveEdge(EdgeIterator it)
        {
            if (it is null) throw new ArgumentNullException(nameof(it));
            if (!ReferenceEquals(it.Host, this)) throw new ArgumentException("Итератор принадлежит другому графу.", nameof(it));
            Edge e = it.NodeInternal;
            if (e == null) throw new InvalidOperationException("Нельзя удалить элемент по итератору конца.");
            if (e.Removed) throw new InvalidOperationException("Ребро уже удалено.");
            Edge next = e.GNext;
            RemoveEdgeCore(e);
            return new EdgeIterator(this, next);
        }

        // ---------------------------------------------------------------- фабрики итераторов
        // Begin/End — прямые, RBegin/REnd — обратные, C* — константные (только чтение).

        public VertexIterator VertexBegin() => new VertexIterator(this, _vFirst);
        public VertexIterator VertexEnd() => new VertexIterator(this, null);
        public ReverseIterator<Vertex> VertexRBegin() => MakeRBegin<Vertex>(VertexEnd());
        public ReverseIterator<Vertex> VertexREnd() => new ReverseIterator<Vertex>(VertexBegin(), true);
        public IBidirectionalIterator<IVertexView<T>> VertexCBegin() => new ConstIterator<IVertexView<T>>(VertexBegin());
        public IBidirectionalIterator<IVertexView<T>> VertexCEnd() => new ConstIterator<IVertexView<T>>(VertexEnd());
        public IBidirectionalIterator<IVertexView<T>> VertexCRBegin() => new ConstIterator<IVertexView<T>>(VertexRBegin());
        public IBidirectionalIterator<IVertexView<T>> VertexCREnd() => new ConstIterator<IVertexView<T>>(VertexREnd());

        public EdgeIterator EdgeBegin() => new EdgeIterator(this, _eFirst);
        public EdgeIterator EdgeEnd() => new EdgeIterator(this, null);
        public ReverseIterator<Edge> EdgeRBegin() => MakeRBegin<Edge>(EdgeEnd());
        public ReverseIterator<Edge> EdgeREnd() => new ReverseIterator<Edge>(EdgeBegin(), true);
        public IBidirectionalIterator<IEdgeView<T>> EdgeCBegin() => new ConstIterator<IEdgeView<T>>(EdgeBegin());
        public IBidirectionalIterator<IEdgeView<T>> EdgeCEnd() => new ConstIterator<IEdgeView<T>>(EdgeEnd());
        public IBidirectionalIterator<IEdgeView<T>> EdgeCRBegin() => new ConstIterator<IEdgeView<T>>(EdgeRBegin());
        public IBidirectionalIterator<IEdgeView<T>> EdgeCREnd() => new ConstIterator<IEdgeView<T>>(EdgeREnd());

        public IncidentEdgeIterator IncidentEdgeBegin(Vertex v) { CheckVertex(v, nameof(v)); return new IncidentEdgeIterator(this, v, v.IncFirst); }
        public IncidentEdgeIterator IncidentEdgeEnd(Vertex v) { CheckVertex(v, nameof(v)); return new IncidentEdgeIterator(this, v, null); }
        public ReverseIterator<Edge> IncidentEdgeRBegin(Vertex v) => MakeRBegin<Edge>(IncidentEdgeEnd(v));
        public ReverseIterator<Edge> IncidentEdgeREnd(Vertex v) => new ReverseIterator<Edge>(IncidentEdgeBegin(v), true);
        public IBidirectionalIterator<IEdgeView<T>> IncidentEdgeCBegin(Vertex v) => new ConstIterator<IEdgeView<T>>(IncidentEdgeBegin(v));
        public IBidirectionalIterator<IEdgeView<T>> IncidentEdgeCEnd(Vertex v) => new ConstIterator<IEdgeView<T>>(IncidentEdgeEnd(v));
        public IBidirectionalIterator<IEdgeView<T>> IncidentEdgeCRBegin(Vertex v) => new ConstIterator<IEdgeView<T>>(IncidentEdgeRBegin(v));
        public IBidirectionalIterator<IEdgeView<T>> IncidentEdgeCREnd(Vertex v) => new ConstIterator<IEdgeView<T>>(IncidentEdgeREnd(v));

        public AdjacentVertexIterator AdjacentVertexBegin(Vertex v) { CheckVertex(v, nameof(v)); return new AdjacentVertexIterator(this, v, v.IncFirst); }
        public AdjacentVertexIterator AdjacentVertexEnd(Vertex v) { CheckVertex(v, nameof(v)); return new AdjacentVertexIterator(this, v, null); }
        public ReverseIterator<Vertex> AdjacentVertexRBegin(Vertex v) => MakeRBegin<Vertex>(AdjacentVertexEnd(v));
        public ReverseIterator<Vertex> AdjacentVertexREnd(Vertex v) => new ReverseIterator<Vertex>(AdjacentVertexBegin(v), true);
        public IBidirectionalIterator<IVertexView<T>> AdjacentVertexCBegin(Vertex v) => new ConstIterator<IVertexView<T>>(AdjacentVertexBegin(v));
        public IBidirectionalIterator<IVertexView<T>> AdjacentVertexCEnd(Vertex v) => new ConstIterator<IVertexView<T>>(AdjacentVertexEnd(v));
        public IBidirectionalIterator<IVertexView<T>> AdjacentVertexCRBegin(Vertex v) => new ConstIterator<IVertexView<T>>(AdjacentVertexRBegin(v));
        public IBidirectionalIterator<IVertexView<T>> AdjacentVertexCREnd(Vertex v) => new ConstIterator<IVertexView<T>>(AdjacentVertexREnd(v));

        private static ReverseIterator<TItem> MakeRBegin<TItem>(IBidirectionalIterator<TItem> end)
        {
            bool hasLast = end.MovePrevious(); // из "конца" — на последний элемент
            return new ReverseIterator<TItem>(end, !hasLast);
        }

        // ---------------------------------------------------------------- сравнение

        /// <summary>
        /// Графы равны, если совпадают количество вершин, значения вершин в порядке их следования
        /// и множества рёбер (рёбра сопоставляются по порядковым номерам вершин).
        /// </summary>
        public bool Equals(Graph<T> other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (_vCount != other._vCount || _eCount != other._eCount) return false;
            List<(int, int)> ea = CanonicalEdges(out List<T> va);
            List<(int, int)> eb = other.CanonicalEdges(out List<T> vb);
            EqualityComparer<T> cmp = EqualityComparer<T>.Default;
            for (int i = 0; i < va.Count; i++)
                if (!cmp.Equals(va[i], vb[i])) return false;
            for (int i = 0; i < ea.Count; i++)
                if (ea[i] != eb[i]) return false;
            return true;
        }

        /// <summary>
        /// Лексикографическое сравнение: число вершин, число рёбер, значения вершин (Comparer&lt;T&gt;.Default —
        /// T должен быть сравнимым), затем отсортированные пары номеров концов рёбер.
        /// </summary>
        public int CompareTo(Graph<T> other)
        {
            if (other is null) return 1;
            if (ReferenceEquals(this, other)) return 0;
            int c = _vCount.CompareTo(other._vCount);
            if (c != 0) return c;
            c = _eCount.CompareTo(other._eCount);
            if (c != 0) return c;
            List<(int, int)> ea = CanonicalEdges(out List<T> va);
            List<(int, int)> eb = other.CanonicalEdges(out List<T> vb);
            Comparer<T> cmp = Comparer<T>.Default;
            for (int i = 0; i < va.Count; i++)
            {
                c = cmp.Compare(va[i], vb[i]);
                if (c != 0) return c;
            }
            for (int i = 0; i < ea.Count; i++)
            {
                c = ea[i].CompareTo(eb[i]);
                if (c != 0) return c;
            }
            return 0;
        }

        public override bool Equals(object obj) => Equals(obj as Graph<T>);

        public override int GetHashCode()
        {
            var h = new HashCode();
            h.Add(_vCount);
            h.Add(_eCount);
            for (Vertex v = _vFirst; v != null; v = v.Next) h.Add(v.Value);
            return h.ToHashCode();
        }

        public static bool operator ==(Graph<T> a, Graph<T> b) => ReferenceEquals(a, null) ? ReferenceEquals(b, null) : a.Equals(b);
        public static bool operator !=(Graph<T> a, Graph<T> b) => !(a == b);
        public static bool operator <(Graph<T> a, Graph<T> b) => Compare(a, b) < 0;
        public static bool operator >(Graph<T> a, Graph<T> b) => Compare(a, b) > 0;
        public static bool operator <=(Graph<T> a, Graph<T> b) => Compare(a, b) <= 0;
        public static bool operator >=(Graph<T> a, Graph<T> b) => Compare(a, b) >= 0;

        private static int Compare(Graph<T> a, Graph<T> b)
        {
            if (ReferenceEquals(a, b)) return 0;
            if (a is null) return -1;
            if (b is null) return 1;
            return a.CompareTo(b);
        }

        private List<(int, int)> CanonicalEdges(out List<T> values)
        {
            values = new List<T>();
            var index = new Dictionary<Vertex, int>();
            for (Vertex v = _vFirst; v != null; v = v.Next)
            {
                index[v] = values.Count;
                values.Add(v.Value);
            }
            var edges = new List<(int, int)>();
            for (Edge e = _eFirst; e != null; e = e.GNext)
            {
                int i = index[e.A], j = index[e.B];
                edges.Add(i < j ? (i, j) : (j, i));
            }
            edges.Sort();
            return edges;
        }

        // ---------------------------------------------------------------- текстовое представление

        /// <summary>Пример: V: {a, b, c}; E: {(a, b), (b, c)}. Строится только через итераторы и ForEach.</summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            bool first = true;
            sb.Append("V: {");
            IteratorAlgorithms.ForEach<Vertex>(VertexBegin(), v =>
            {
                if (!first) sb.Append(", ");
                first = false;
                sb.Append(v.ToString());
            });
            sb.Append("}; E: {");
            first = true;
            IteratorAlgorithms.ForEach<Edge>(EdgeBegin(), e =>
            {
                if (!first) sb.Append(", ");
                first = false;
                sb.Append(e.ToString());
            });
            sb.Append('}');
            return sb.ToString();
        }

        // ---------------------------------------------------------------- внутренние операции

        private void CheckVertex(Vertex v, string name)
        {
            if (v == null) throw new ArgumentNullException(name);
            if (!ReferenceEquals(v.Owner, this) || v.Removed)
                throw new ArgumentException("Вершина не принадлежит этому графу или уже удалена.", name);
        }

        private void CheckEdge(Edge e, string name)
        {
            if (e == null) throw new ArgumentNullException(name);
            if (!ContainsEdge(e))
                throw new ArgumentException("Ребро не принадлежит этому графу или уже удалено.", name);
        }

        private static void LinkIncident(Vertex v, Edge e)
        {
            e.SetPrev(v, v.IncLast);
            e.SetNext(v, null);
            if (v.IncLast != null) v.IncLast.SetNext(v, e); else v.IncFirst = e;
            v.IncLast = e;
            v.Degree++;
        }

        private static void UnlinkIncident(Vertex v, Edge e)
        {
            Edge prev = e.PrevOf(v), next = e.NextOf(v);
            if (prev != null) prev.SetNext(v, next); else v.IncFirst = next;
            if (next != null) next.SetPrev(v, prev); else v.IncLast = prev;
            v.Degree--;
        }

        private void RemoveEdgeCore(Edge e)
        {
            UnlinkIncident(e.A, e);
            UnlinkIncident(e.B, e);
            if (e.GPrev != null) e.GPrev.GNext = e.GNext; else _eFirst = e.GNext;
            if (e.GNext != null) e.GNext.GPrev = e.GPrev; else _eLast = e.GPrev;
            e.Removed = true;
            _eCount--;
        }

        private void RemoveVertexCore(Vertex v)
        {
            while (v.IncFirst != null) RemoveEdgeCore(v.IncFirst);
            if (v.Prev != null) v.Prev.Next = v.Next; else _vFirst = v.Next;
            if (v.Next != null) v.Next.Prev = v.Prev; else _vLast = v.Prev;
            v.Removed = true;
            _vCount--;
        }
    }
}
