using System;
using System.Collections.Generic;

namespace Framework.Core
{
    /// <summary>
    /// Generic binary min-heap priority queue (smallest priority dequeued first).
    /// The building block A* pathfinding needs; the corpus only had this in the
    /// procedural-generation project, so it is promoted to a first-class Core utility.
    /// </summary>
    public class PriorityQueue<TElement, TPriority>
    {
        private readonly List<(TElement element, TPriority priority)> _heap = new();
        private readonly IComparer<TPriority> _comparer;

        public PriorityQueue(IComparer<TPriority> comparer = null)
            => _comparer = comparer ?? Comparer<TPriority>.Default;

        public int Count => _heap.Count;

        public void Clear() => _heap.Clear();

        public void Enqueue(TElement element, TPriority priority)
        {
            _heap.Add((element, priority));
            SiftUp(_heap.Count - 1);
        }

        public TElement Dequeue()
        {
            if (_heap.Count == 0) throw new InvalidOperationException("Priority queue is empty.");

            var root = _heap[0].element;
            int last = _heap.Count - 1;
            _heap[0] = _heap[last];
            _heap.RemoveAt(last);
            if (_heap.Count > 0) SiftDown(0);
            return root;
        }

        public bool TryDequeue(out TElement element)
        {
            if (_heap.Count == 0)
            {
                element = default;
                return false;
            }
            element = Dequeue();
            return true;
        }

        public TElement Peek()
        {
            if (_heap.Count == 0) throw new InvalidOperationException("Priority queue is empty.");
            return _heap[0].element;
        }

        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (_comparer.Compare(_heap[index].priority, _heap[parent].priority) >= 0) break;
                (_heap[index], _heap[parent]) = (_heap[parent], _heap[index]);
                index = parent;
            }
        }

        private void SiftDown(int index)
        {
            int count = _heap.Count;
            while (true)
            {
                int smallest = index;
                int left = 2 * index + 1;
                int right = 2 * index + 2;

                if (left < count && _comparer.Compare(_heap[left].priority, _heap[smallest].priority) < 0)
                    smallest = left;
                if (right < count && _comparer.Compare(_heap[right].priority, _heap[smallest].priority) < 0)
                    smallest = right;
                if (smallest == index) break;

                (_heap[index], _heap[smallest]) = (_heap[smallest], _heap[index]);
                index = smallest;
            }
        }
    }
}
