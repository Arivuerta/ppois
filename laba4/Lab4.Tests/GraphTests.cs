using System;
using System.Collections.Generic;
using System.Linq;
using Lab4.Containers;
using Xunit;
using SGraph = Lab4.Containers.Graph<string>;

namespace Lab4.Tests
{
    public class GraphTests
    {
        /// <summary>Граф: вершины a, b, c, d; рёбра ab, bc, ac (в порядке добавления); d изолирована.</summary>
        private sealed class Fx
        {
            public readonly SGraph G = new SGraph();
            public readonly SGraph.Vertex A, B, C, D;
            public readonly SGraph.Edge AB, BC, AC;

            public Fx()
            {
                A = G.AddVertex("a");
                B = G.AddVertex("b");
                C = G.AddVertex("c");
                D = G.AddVertex("d");
                AB = G.AddEdge(A, B);
                BC = G.AddEdge(B, C);
                AC = G.AddEdge(A, C);
            }
        }

        private static List<TItem> L<TItem>(IBidirectionalIterator<TItem> it) => IteratorAlgorithms.ToSequence(it).ToList();
        private static List<string> Names(IEnumerable<SGraph.Vertex> vs) => vs.Select(v => v.Value).ToList();
        private static List<string> Names(IEnumerable<IVertexView<string>> vs) => vs.Select(v => v.Value).ToList();
        private static List<string> Edges(IEnumerable<SGraph.Edge> es) => es.Select(e => e.ToString()).ToList();

        // ------------------------------------------------------------ базовые свойства

        [Fact]
        public void NewGraphIsEmpty()
        {
            var g = new SGraph();
            Assert.True(g.IsEmpty());
            Assert.Equal(0, g.VertexCount);
            Assert.Equal(0, g.EdgeCount);
            Assert.Equal("V: {}; E: {}", g.ToString());
            Assert.True(g.VertexBegin() == g.VertexEnd());
            Assert.True(g.EdgeBegin().IsEnd);
            Assert.True(g.VertexRBegin().IsEnd);
            Assert.True(g.VertexRBegin().Equals(g.VertexREnd()));
            Assert.False(g.VertexRBegin().MovePrevious());
        }

        [Fact]
        public void AddsAndFindsVertices()
        {
            var f = new Fx();
            Assert.False(f.G.IsEmpty());
            Assert.Equal(4, f.G.VertexCount);
            Assert.Equal(3, f.G.EdgeCount);
            Assert.True(f.G.ContainsVertex(f.A));
            Assert.False(f.G.ContainsVertex(null));
            Assert.False(f.G.ContainsVertex(new SGraph().AddVertex("x")));
            Assert.Same(f.C, f.G.FindVertex("c"));
            Assert.Null(f.G.FindVertex("zzz"));
            f.A.Value = "z";
            Assert.Equal("z", f.G.FindVertex("z").Value);
            Assert.Equal("V: {z, b, c, d}; E: {(z, b), (b, c), (z, c)}", f.G.ToString());
        }

        [Fact]
        public void NullVertexValueIsPrintedAsNull()
        {
            var g = new SGraph();
            g.AddVertex(null);
            Assert.Equal("V: {null}; E: {}", g.ToString());
        }

        [Fact]
        public void ContainsEdgeWorksForBothDirections()
        {
            var f = new Fx();
            Assert.True(f.G.ContainsEdge(f.A, f.B));
            Assert.True(f.G.ContainsEdge(f.B, f.A));
            Assert.False(f.G.ContainsEdge(f.A, f.D));
            Assert.False(f.G.ContainsEdge(f.A, f.A));
            Assert.False(f.G.ContainsEdge(null, f.A));
            Assert.True(f.G.ContainsEdge(f.AB));
            Assert.False(f.G.ContainsEdge((SGraph.Edge)null));
            Assert.False(f.G.ContainsEdge(new Fx().AB));
            Assert.Same(f.AB, f.G.FindEdge(f.B, f.A));
            Assert.Null(f.G.FindEdge(f.A, f.D));
        }

        [Fact]
        public void ComputesDegrees()
        {
            var f = new Fx();
            Assert.Equal(2, f.G.Degree(f.A));
            Assert.Equal(0, f.G.Degree(f.D));
            Assert.Equal(2, f.G.EdgeDegree(f.AB));
            Assert.Throws<ArgumentNullException>(() => f.G.Degree(null));
            Assert.Throws<ArgumentNullException>(() => f.G.EdgeDegree(null));
            f.G.RemoveEdge(f.AB);
            Assert.Throws<ArgumentException>(() => f.G.EdgeDegree(f.AB));
            Assert.Equal(1, f.G.Degree(f.A));
        }

        [Fact]
        public void AddEdgeValidatesArguments()
        {
            var f = new Fx();
            SGraph.Vertex foreign = new SGraph().AddVertex("x");
            Assert.Throws<ArgumentNullException>(() => f.G.AddEdge(null, f.A));
            Assert.Throws<ArgumentException>(() => f.G.AddEdge(f.A, f.A));
            Assert.Throws<ArgumentException>(() => f.G.AddEdge(f.A, foreign));
            Assert.Throws<InvalidOperationException>(() => f.G.AddEdge(f.B, f.A));
            Assert.Equal(3, f.G.EdgeCount);
        }

        // ------------------------------------------------------------ удаление

        [Fact]
        public void RemovesEdgesInAllPositions()
        {
            var g = new SGraph();
            var c = g.AddVertex("c");
            var x = g.AddVertex("x");
            var y = g.AddVertex("y");
            var z = g.AddVertex("z");
            var e1 = g.AddEdge(c, x);
            var e2 = g.AddEdge(c, y);
            var e3 = g.AddEdge(c, z);
            g.RemoveEdge(e2);                       // средний в списке c и в общем списке
            Assert.Equal(new[] { "(c, x)", "(c, z)" }, Edges(L(g.IncidentEdgeBegin(c))));
            Assert.Equal(2, g.Degree(c));
            g.RemoveEdge(c, x);                     // первый
            g.RemoveEdge(e3);                       // последний (и единственный)
            Assert.Equal(0, g.EdgeCount);
            Assert.True(g.EdgeBegin().IsEnd);
            Assert.True(e1.IsRemoved && e2.IsRemoved && e3.IsRemoved);
            Assert.False(g.ContainsEdge(e1));
        }

        [Fact]
        public void RemoveEdgeValidatesArguments()
        {
            var f = new Fx();
            Assert.Throws<InvalidOperationException>(() => f.G.RemoveEdge(f.A, f.D));
            Assert.Throws<ArgumentNullException>(() => f.G.RemoveEdge((SGraph.Edge)null));
            Assert.Throws<ArgumentNullException>(() => f.G.RemoveEdge(null, f.A));
            f.G.RemoveEdge(f.BC);
            Assert.Throws<ArgumentException>(() => f.G.RemoveEdge(f.BC));
        }

        [Fact]
        public void RemoveVertexRemovesIncidentEdges()
        {
            var f = new Fx();
            f.G.RemoveVertex(f.B);                  // вершина из середины списка
            Assert.Equal(3, f.G.VertexCount);
            Assert.Equal(1, f.G.EdgeCount);
            Assert.True(f.B.IsRemoved);
            Assert.True(f.AB.IsRemoved && f.BC.IsRemoved);
            Assert.False(f.G.ContainsVertex(f.B));
            Assert.Equal(new[] { "a", "c", "d" }, Names(L(f.G.VertexBegin())));
            Assert.Equal(1, f.G.Degree(f.A));
            Assert.Throws<ArgumentException>(() => f.G.Degree(f.B));
            f.G.RemoveVertex(f.A);                  // первая
            f.G.RemoveVertex(f.D);                  // последняя
            Assert.Equal(new[] { "c" }, Names(L(f.G.VertexBegin())));
            Assert.Equal(0, f.G.EdgeCount);
            Assert.Throws<ArgumentNullException>(() => f.G.RemoveVertex((SGraph.Vertex)null));
        }

        [Fact]
        public void ClearInvalidatesHandles()
        {
            var f = new Fx();
            f.G.Clear();
            Assert.True(f.G.IsEmpty());
            Assert.Equal(0, f.G.EdgeCount);
            Assert.True(f.A.IsRemoved);
            Assert.True(f.AB.IsRemoved);
            Assert.False(f.G.ContainsVertex(f.A));
            var v = f.G.AddVertex("new");
            Assert.Equal(1, f.G.VertexCount);
            Assert.Equal("V: {new}; E: {}", f.G.ToString());
            Assert.NotNull(v);
        }

        // ------------------------------------------------------------ итераторы

        [Fact]
        public void VertexIteratorsAllDirections()
        {
            var f = new Fx();
            Assert.Equal(new[] { "a", "b", "c", "d" }, Names(L(f.G.VertexBegin())));
            Assert.Equal(new[] { "d", "c", "b", "a" }, Names(L(f.G.VertexRBegin())));
            Assert.Equal(new[] { "a", "b", "c", "d" }, Names(L(f.G.VertexCBegin())));
            Assert.Equal(new[] { "d", "c", "b", "a" }, Names(L(f.G.VertexCRBegin())));
            Assert.True(f.G.VertexCEnd().IsEnd);
            Assert.True(f.G.VertexCREnd().IsEnd);
            Assert.True(f.G.VertexCBegin().Equals(f.G.VertexCBegin()));
            Assert.False(f.G.VertexCBegin().Equals(f.G.VertexCEnd()));
            Assert.Equal(f.G.VertexCBegin().GetHashCode(), f.G.VertexCBegin().GetHashCode());
            Assert.False(f.G.VertexCBegin().Equals("x"));
        }

        [Fact]
        public void EdgeIteratorsAllDirections()
        {
            var f = new Fx();
            Assert.Equal(new[] { "(a, b)", "(b, c)", "(a, c)" }, Edges(L(f.G.EdgeBegin())));
            Assert.Equal(new[] { "(a, c)", "(b, c)", "(a, b)" }, Edges(L(f.G.EdgeRBegin())));
            Assert.Equal(3, L(f.G.EdgeCBegin()).Count);
            Assert.Equal(3, L(f.G.EdgeCRBegin()).Count);
            Assert.Same(f.AB, f.G.EdgeCBegin().Current);
            Assert.Equal("a", f.G.EdgeCBegin().Current.First.Value);
            Assert.Equal("b", f.G.EdgeCBegin().Current.Second.Value);
            Assert.True(f.G.EdgeCEnd().IsEnd);
            Assert.True(f.G.EdgeCREnd().IsEnd);
        }

        [Fact]
        public void IncidentEdgeIteratorsAllDirections()
        {
            var f = new Fx();
            Assert.Equal(new[] { "(a, b)", "(a, c)" }, Edges(L(f.G.IncidentEdgeBegin(f.A))));
            Assert.Equal(new[] { "(a, c)", "(a, b)" }, Edges(L(f.G.IncidentEdgeRBegin(f.A))));
            Assert.Equal(new[] { "(a, b)", "(b, c)" }, Edges(L(f.G.IncidentEdgeBegin(f.B))));
            Assert.Equal(new[] { "(b, c)", "(a, c)" }, Edges(L(f.G.IncidentEdgeBegin(f.C))));
            Assert.Equal(2, L(f.G.IncidentEdgeCBegin(f.A)).Count);
            Assert.Equal(2, L(f.G.IncidentEdgeCRBegin(f.A)).Count);
            Assert.True(f.G.IncidentEdgeCEnd(f.A).IsEnd);
            Assert.True(f.G.IncidentEdgeCREnd(f.A).IsEnd);
            Assert.True(f.G.IncidentEdgeBegin(f.D).IsEnd);
            Assert.True(f.G.IncidentEdgeRBegin(f.D).IsEnd);
            Assert.False(f.G.IncidentEdgeBegin(f.A).Equals(f.G.IncidentEdgeBegin(f.B)));
            Assert.False(f.G.IncidentEdgeEnd(f.A).Equals(f.G.IncidentEdgeEnd(f.B)));
            Assert.True(f.G.IncidentEdgeEnd(f.A) == f.G.IncidentEdgeEnd(f.A));
        }

        [Fact]
        public void AdjacentVertexIteratorsAllDirections()
        {
            var f = new Fx();
            Assert.Equal(new[] { "b", "c" }, Names(L(f.G.AdjacentVertexBegin(f.A))));
            Assert.Equal(new[] { "c", "b" }, Names(L(f.G.AdjacentVertexRBegin(f.A))));
            Assert.Equal(new[] { "a", "c" }, Names(L(f.G.AdjacentVertexBegin(f.B))));
            Assert.Equal(new[] { "b", "a" }, Names(L(f.G.AdjacentVertexBegin(f.C))));
            Assert.Equal(new[] { "b", "c" }, Names(L(f.G.AdjacentVertexCBegin(f.A))));
            Assert.Equal(new[] { "c", "b" }, Names(L(f.G.AdjacentVertexCRBegin(f.A))));
            Assert.True(f.G.AdjacentVertexCEnd(f.A).IsEnd);
            Assert.True(f.G.AdjacentVertexCREnd(f.A).IsEnd);
            Assert.True(f.G.AdjacentVertexEnd(f.D).IsEnd);
            Assert.True(f.G.AdjacentVertexREnd(f.D).IsEnd);
            Assert.Throws<ArgumentNullException>(() => f.G.AdjacentVertexBegin(null));
            Assert.Throws<ArgumentException>(() => f.G.IncidentEdgeBegin(new SGraph().AddVertex("x")));
        }

        [Fact]
        public void ForwardIteratorBoundaries()
        {
            var f = new Fx();
            var it = f.G.VertexBegin();
            Assert.False(it.MovePrevious());
            Assert.Equal("a", it.Current.Value);
            Assert.True(it.MoveNext());
            Assert.True(it.MoveNext());
            Assert.True(it.MoveNext());
            Assert.Equal("d", it.Current.Value);
            Assert.False(it.MoveNext());
            Assert.True(it.IsEnd);
            Assert.False(it.MoveNext());
            Assert.Throws<InvalidOperationException>(() => it.Current);
            Assert.True(it.MovePrevious());               // из конца — на последний
            Assert.Equal("d", it.Current.Value);
            Assert.True(it.MovePrevious());
            Assert.Equal("c", it.Current.Value);
        }

        [Fact]
        public void ReverseIteratorBoundaries()
        {
            var f = new Fx();
            var r = f.G.VertexRBegin();
            Assert.False(r.MovePrevious());
            Assert.Equal("d", r.Current.Value);
            Assert.Equal("d", r.Base.Current.Value);
            while (r.MoveNext()) { }
            Assert.True(r.IsEnd);
            Assert.False(r.MoveNext());
            Assert.Throws<InvalidOperationException>(() => r.Current);
            Assert.True(r.Equals(f.G.VertexREnd()));
            Assert.Equal(f.G.VertexREnd().GetHashCode(), r.GetHashCode());
            Assert.True(r.MovePrevious());
            Assert.Equal("a", r.Current.Value);
            Assert.False(f.G.VertexRBegin().Equals(f.G.VertexREnd()));
            Assert.False(r.Equals(null));
            Assert.Throws<ArgumentNullException>(() => new ReverseIterator<int>(null, false));
            Assert.Throws<ArgumentNullException>(() => new ConstIterator<int>(null));
        }

        [Fact]
        public void IteratorEqualityAndOperators()
        {
            var f = new Fx();
            var b1 = f.G.VertexBegin();
            var b2 = f.G.VertexBegin();
            Assert.True(b1 == b2);
            Assert.False(b1 != b2);
            Assert.True(b1 != f.G.VertexEnd());
            Assert.True(f.G.VertexEnd() == f.G.VertexEnd());
            b2.MoveNext();
            Assert.False(b1 == b2);
            Assert.False(b1.Equals(null));
            Assert.False(b1.Equals(f.G.EdgeBegin()));
            Assert.False(b1.Equals(new Fx().G.VertexBegin()));
            Assert.Equal(b1.GetHashCode(), f.G.VertexBegin().GetHashCode());
            Assert.Equal(0, f.G.VertexEnd().GetHashCode());
            SGraph.VertexIterator nul = null;
            Assert.True(nul == null);
            Assert.True(b1 != null);
            Assert.False(nul == b1);
        }

        [Fact]
        public void IteratorsDetectRemovedElements()
        {
            var f = new Fx();
            var vit = f.G.VertexBegin();
            var eit = f.G.IncidentEdgeBegin(f.A);
            f.G.RemoveVertex(f.A);
            Assert.Throws<InvalidOperationException>(() => vit.Current);
            Assert.Throws<InvalidOperationException>(() => vit.MoveNext());
            Assert.Throws<InvalidOperationException>(() => vit.MovePrevious());
            Assert.Throws<InvalidOperationException>(() => eit.Current);
        }

        // ------------------------------------------------------------ удаление по итератору

        [Fact]
        public void RemovesVertexByIterator()
        {
            var f = new Fx();
            var it = f.G.VertexBegin();
            it.MoveNext();                                     // b
            var next = f.G.RemoveVertex(it);
            Assert.Equal("c", next.Current.Value);
            Assert.Equal(new[] { "a", "c", "d" }, Names(L(f.G.VertexBegin())));
            Assert.Equal(1, f.G.EdgeCount);
            var last = f.G.VertexRBegin().Base;                // прямой итератор на d
            Assert.True(f.G.RemoveVertex((SGraph.VertexIterator)last).IsEnd);
        }

        [Fact]
        public void RemoveVertexByIteratorValidates()
        {
            var f = new Fx();
            Assert.Throws<ArgumentNullException>(() => f.G.RemoveVertex((SGraph.VertexIterator)null));
            Assert.Throws<InvalidOperationException>(() => f.G.RemoveVertex(f.G.VertexEnd()));
            Assert.Throws<ArgumentException>(() => f.G.RemoveVertex(new Fx().G.VertexBegin()));
            var it = f.G.VertexBegin();
            f.G.RemoveVertex(f.A);
            Assert.Throws<InvalidOperationException>(() => f.G.RemoveVertex(it));
        }

        [Fact]
        public void RemovesEdgeByIterator()
        {
            var f = new Fx();
            var it = f.G.EdgeBegin();
            it.MoveNext();                                     // bc
            var next = f.G.RemoveEdge(it);
            Assert.Same(f.AC, next.Current);
            Assert.Equal(2, f.G.EdgeCount);
            Assert.True(f.G.RemoveEdge(next).IsEnd);
            Assert.Equal(1, f.G.EdgeCount);
        }

        [Fact]
        public void RemoveEdgeByIteratorValidates()
        {
            var f = new Fx();
            Assert.Throws<ArgumentNullException>(() => f.G.RemoveEdge((SGraph.EdgeIterator)null));
            Assert.Throws<InvalidOperationException>(() => f.G.RemoveEdge(f.G.EdgeEnd()));
            Assert.Throws<ArgumentException>(() => f.G.RemoveEdge(new Fx().G.EdgeBegin()));
            var it = f.G.EdgeBegin();
            f.G.RemoveEdge(f.AB);
            Assert.Throws<InvalidOperationException>(() => f.G.RemoveEdge(it));
        }

        // ------------------------------------------------------------ копирование и сравнение

        [Fact]
        public void CopyConstructorMakesIndependentCopy()
        {
            var f = new Fx();
            var copy = new SGraph(f.G);
            Assert.True(copy == f.G);
            Assert.Equal(4, copy.VertexCount);
            Assert.Equal(3, copy.EdgeCount);
            Assert.False(copy.ContainsVertex(f.A));
            copy.AddVertex("e");
            copy.RemoveVertex(copy.FindVertex("a"));
            Assert.Equal(4, f.G.VertexCount);
            Assert.Equal(3, f.G.EdgeCount);
            Assert.Throws<ArgumentNullException>(() => new SGraph(null));
        }

        [Fact]
        public void CopyFromReplacesContent()
        {
            var f = new Fx();
            var target = new SGraph();
            target.AddVertex("old");
            target.CopyFrom(f.G);
            Assert.True(target == f.G);
            target.CopyFrom(target);                    // самоприсваивание
            Assert.Equal(4, target.VertexCount);
            Assert.Throws<ArgumentNullException>(() => target.CopyFrom(null));
        }

        [Fact]
        public void EqualityIgnoresEdgeOrderAndDirection()
        {
            var g1 = new SGraph();
            var a1 = g1.AddVertex("a"); var b1 = g1.AddVertex("b"); var c1 = g1.AddVertex("c");
            g1.AddEdge(a1, b1); g1.AddEdge(b1, c1);
            var g2 = new SGraph();
            var a2 = g2.AddVertex("a"); var b2 = g2.AddVertex("b"); var c2 = g2.AddVertex("c");
            g2.AddEdge(c2, b2); g2.AddEdge(b2, a2);
            Assert.True(g1 == g2);
            Assert.True(g1.Equals((object)g2));
            Assert.Equal(g1.GetHashCode(), g2.GetHashCode());
            Assert.Equal(0, g1.CompareTo(g2));
            Assert.True(g1 <= g2 && g1 >= g2);
        }

        [Fact]
        public void ComparisonOperators()
        {
            var f = new Fx();
            var bigger = new SGraph(f.G);
            bigger.AddVertex("e");
            Assert.True(f.G != bigger);
            Assert.True(f.G < bigger);
            Assert.True(bigger > f.G);
            Assert.True(f.G <= bigger);
            Assert.True(bigger >= f.G);
            Assert.False(f.G.Equals(bigger));

            // одинаковые размеры, различаются значения
            var x = new SGraph(); x.AddVertex("a"); x.AddVertex("b");
            var y = new SGraph(); y.AddVertex("a"); y.AddVertex("c");
            Assert.True(x < y);
            Assert.False(x == y);

            // одинаковые значения, различаются рёбра
            var p = new SGraph(); var p0 = p.AddVertex("a"); var p1 = p.AddVertex("b"); var p2 = p.AddVertex("c"); p.AddEdge(p0, p1);
            var q = new SGraph(); var q0 = q.AddVertex("a"); var q1 = q.AddVertex("b"); var q2 = q.AddVertex("c"); q.AddEdge(q0, q2);
            Assert.True(p < q);
            Assert.False(p == q);

            // одинаковое число рёбер, разное число вершин
            var r = new SGraph(); r.AddVertex("a");
            Assert.True(r < p);
            Assert.False(r.Equals(p));
        }

        [Fact]
        public void NullAndSelfComparison()
        {
            var f = new Fx();
            SGraph nul = null;
            Assert.True(nul == null);
            Assert.False(f.G == null);
            Assert.True(f.G != null);
            Assert.True(f.G > null);
            Assert.True(nul < f.G);
            Assert.True(nul <= nul);
            Assert.Equal(1, f.G.CompareTo(null));
            Assert.Equal(0, f.G.CompareTo(f.G));
            Assert.True(f.G.Equals(f.G));
            Assert.False(f.G.Equals((SGraph)null));
            Assert.False(f.G.Equals("graph"));
        }

        [Fact]
        public void WorksWithValueTypes()
        {
            var g = new Graph<int>();
            var a = g.AddVertex(1);
            var b = g.AddVertex(2);
            g.AddEdge(a, b);
            Assert.Equal("V: {1, 2}; E: {(1, 2)}", g.ToString());
            Assert.Same(b, g.FindVertex(2));
            Assert.True(new Graph<int>(g) == g);
        }

        // ------------------------------------------------------------ алгоритмы обхода

        [Fact]
        public void IteratorAlgorithmsWork()
        {
            var f = new Fx();
            var seen = new List<string>();
            IteratorAlgorithms.ForEach<SGraph.Vertex>(f.G.VertexBegin(), v => seen.Add(v.Value));
            Assert.Equal(new[] { "a", "b", "c", "d" }, seen);
            Assert.Throws<ArgumentNullException>(() => IteratorAlgorithms.ForEach<int>(null, x => { }));
            Assert.Throws<ArgumentNullException>(() => IteratorAlgorithms.ForEach<SGraph.Vertex>(f.G.VertexBegin(), null));
            Assert.Throws<ArgumentNullException>(() => IteratorAlgorithms.ToSequence<int>(null).ToList());
        }
    }
}
