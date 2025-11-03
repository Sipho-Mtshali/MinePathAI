namespace MinePathAI.Algorithms;

public sealed class PriorityQueue<T>
{
	private readonly List<(T Item, float Priority)> _heap = new();

	public int Count => _heap.Count;

	public void Enqueue(T item, float priority)
	{
		_heap.Add((item, priority));
		BubbleUp(_heap.Count - 1);
	}

	public T Dequeue()
	{
		var root = _heap[0].Item;
		var last = _heap[^1];
		_heap.RemoveAt(_heap.Count - 1);
		if (_heap.Count > 0)
		{
			_heap[0] = last;
			BubbleDown(0);
		}
		return root;
	}

	public bool Any() => _heap.Count > 0;

	private void BubbleUp(int idx)
	{
		while (idx > 0)
		{
			var parent = (idx - 1) / 2;
			if (_heap[idx].Priority >= _heap[parent].Priority) break;
			(_heap[idx], _heap[parent]) = (_heap[parent], _heap[idx]);
			idx = parent;
		}
	}

	private void BubbleDown(int idx)
	{
		while (true)
		{
			var left = idx * 2 + 1;
			var right = idx * 2 + 2;
			var smallest = idx;
			if (left < _heap.Count && _heap[left].Priority < _heap[smallest].Priority) smallest = left;
			if (right < _heap.Count && _heap[right].Priority < _heap[smallest].Priority) smallest = right;
			if (smallest == idx) break;
			(_heap[idx], _heap[smallest]) = (_heap[smallest], _heap[idx]);
			idx = smallest;
		}
	}
}


