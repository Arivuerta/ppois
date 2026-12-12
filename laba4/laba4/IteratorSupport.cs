using System;
using System.Collections.Generic;

namespace Lab4.Containers
{
    /// <summary>
    /// Двунаправленный итератор в стиле STL. Позиция "конец" (past-the-end) — IsEnd == true.
    /// Out-параметр делает интерфейс ковариантным: итератор по Vertex можно
    /// использовать как итератор по IVertexView (это и есть "константный" итератор).
    /// </summary>
    public interface IBidirectionalIterator<out TItem>
    {
        /// <summary>Текущий элемент. На позиции "конец" выбрасывает InvalidOperationException.</summary>
        TItem Current { get; }
        bool IsEnd { get; }
        /// <summary>Шаг вперёд. true — итератор указывает на элемент, false — достигнут конец.</summary>
        bool MoveNext();
        /// <summary>Шаг назад (из "конца" — на последний элемент). false — предыдущего элемента нет.</summary>
        bool MovePrevious();
    }

    /// <summary>Вершина только для чтения.</summary>
    public interface IVertexView<T>
    {
        T Value { get; }
    }

    /// <summary>Ребро только для чтения.</summary>
    public interface IEdgeView<T>
    {
        IVertexView<T> First { get; }
        IVertexView<T> Second { get; }
    }

    /// <summary>Обратный итератор-адаптер (аналог std::reverse_iterator).</summary>
    public sealed class ReverseIterator<TItem> : IBidirectionalIterator<TItem>
    {
        private readonly IBidirectionalIterator<TItem> _inner;
        private bool _ended;

        /// <param name="inner">Прямой итератор, на элемент которого указывает обратный.</param>
        /// <param name="ended">true — позиция rend (за первым элементом в обратном порядке).</param>
        public ReverseIterator(IBidirectionalIterator<TItem> inner, bool ended)
        {
            if (inner == null) throw new ArgumentNullException(nameof(inner));
            _inner = inner;
            _ended = ended;
        }

        /// <summary>Прямой итератор, соответствующий текущей позиции.</summary>
        public IBidirectionalIterator<TItem> Base => _inner;

        public bool IsEnd => _ended;

        public TItem Current
        {
            get
            {
                if (_ended) throw new InvalidOperationException("Итератор находится за пределами контейнера.");
                return _inner.Current;
            }
        }

        public bool MoveNext()
        {
            if (_ended) return false;
            if (!_inner.MovePrevious())
            {
                _ended = true;
                return false;
            }
            return true;
        }

        public bool MovePrevious()
        {
            if (_ended)
            {
                if (_inner.IsEnd) return false; // пустой контейнер
                _ended = false;
                return true;
            }
            if (!_inner.MoveNext())
            {
                _inner.MovePrevious(); // вернуться на последний элемент прямого порядка
                return false;
            }
            return true;
        }

        public override bool Equals(object obj)
        {
            var o = obj as ReverseIterator<TItem>;
            return o != null && _ended == o._ended && _inner.Equals(o._inner);
        }

        public override int GetHashCode() => _inner.GetHashCode() ^ (_ended ? 1 : 0);
    }

    /// <summary>Обёртка, скрывающая конкретный (изменяемый) тип итератора: итератор только для чтения.</summary>
    public sealed class ConstIterator<TItem> : IBidirectionalIterator<TItem>
    {
        private readonly IBidirectionalIterator<TItem> _inner;

        public ConstIterator(IBidirectionalIterator<TItem> inner)
        {
            if (inner == null) throw new ArgumentNullException(nameof(inner));
            _inner = inner;
        }

        public TItem Current => _inner.Current;
        public bool IsEnd => _inner.IsEnd;
        public bool MoveNext() => _inner.MoveNext();
        public bool MovePrevious() => _inner.MovePrevious();

        public override bool Equals(object obj)
        {
            var o = obj as ConstIterator<TItem>;
            return o != null && _inner.Equals(o._inner);
        }

        public override int GetHashCode() => _inner.GetHashCode();
    }

    /// <summary>Обобщённые алгоритмы обхода (аналог std::for_each).</summary>
    public static class IteratorAlgorithms
    {
        /// <summary>Вызывает action для каждого элемента от текущей позиции итератора до конца. Итератор при этом сдвигается.</summary>
        public static void ForEach<TItem>(IBidirectionalIterator<TItem> first, Action<TItem> action)
        {
            if (first == null) throw new ArgumentNullException(nameof(first));
            if (action == null) throw new ArgumentNullException(nameof(action));
            while (!first.IsEnd)
            {
                action(first.Current);
                first.MoveNext();
            }
        }

        /// <summary>Ленивая последовательность элементов от текущей позиции до конца.</summary>
        public static IEnumerable<TItem> ToSequence<TItem>(IBidirectionalIterator<TItem> first)
        {
            if (first == null) throw new ArgumentNullException(nameof(first));
            while (!first.IsEnd)
            {
                yield return first.Current;
                first.MoveNext();
            }
        }
    }
}
