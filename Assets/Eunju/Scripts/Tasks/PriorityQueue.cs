using System.Collections.Generic;

/// <summary>
/// 최소 힙 기반의 제네릭 우선순위 큐 (PriorityQueue)
/// T는 IComparable<T>을 구현해야 하며, 값이 작을수록 높은 우선순위를 가짐
/// </summary>
public class PriorityQueue<T> where T : System.IComparable<T>
{
    private List<T> heap = new();

    /// <summary>
    /// 현재 큐에 있는 요소 수
    /// </summary>
    public int Count => heap.Count;

    /// <summary>
    /// 요소를 우선순위 큐에 추가 (heapify-up 수행)
    /// </summary>
    public void Enqueue(T item)
    {
        heap.Add(item);
        int i = heap.Count - 1;

        // 부모 노드와 비교하며 위로 올림
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (heap[i].CompareTo(heap[parent]) >= 0)
                break;

            (heap[i], heap[parent]) = (heap[parent], heap[i]);
            i = parent;
        }
    }

    /// <summary>
    /// 가장 우선순위가 높은 요소를 꺼내 반환 (heapify-down 수행)
    /// </summary>
    public T Dequeue()
    {
        if (heap.Count == 0) return default;

        T root = heap[0];               // 최상위 요소
        T last = heap[^1];              // 마지막 요소
        heap.RemoveAt(heap.Count - 1);  // 제거

        if (heap.Count == 0)
            return root;

        heap[0] = last;
        int i = 0;

        // 자식 노드들과 비교하며 아래로 내림
        while (true)
        {
            int left = 2 * i + 1;
            int right = 2 * i + 2;
            int smallest = i;

            if (left < heap.Count && heap[left].CompareTo(heap[smallest]) < 0)
                smallest = left;
            if (right < heap.Count && heap[right].CompareTo(heap[smallest]) < 0)
                smallest = right;

            if (smallest == i)
                break;

            (heap[i], heap[smallest]) = (heap[smallest], heap[i]);
            i = smallest;
        }

        return root;
    }
}
