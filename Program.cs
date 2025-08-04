public class Solution
{
    public static int[] SortKSortedArray(int[] arr, int k)
    {
        // Handle edge cases
        if (arr == null || arr.Length == 0) return arr!;
        if (k < 0) throw new ArgumentException("k must be non-negative");

        int n = arr.Length;
        // If k is larger than or equal to array length, sort the entire array
        if (k >= n) k = n - 1;

        // Create a min-heap using PriorityQueue
        // Store tuples of (value, index) to handle duplicates cleanly
        var minHeap = new PriorityQueue<int, int>(Comparer<int>.Create((a, b) => a - b));

        // Add first k+1 elements to the heap
        for (int i = 0; i <= Math.Min(k, n - 1); i++)
        {
            minHeap.Enqueue(arr[i], arr[i]);
        }

        // Initialize result array
        int[] result = new int[n];
        int resultIndex = 0;

        // Process the array
        for (int i = k + 1; i < n; i++)
        {
            // Extract the smallest element from the heap
            result[resultIndex++] = minHeap.Dequeue();
            // Add the next element to the heap
            minHeap.Enqueue(arr[i], arr[i]);
        }

        // Extract remaining elements from the heap
        while (minHeap.Count > 0)
        {
            result[resultIndex++] = minHeap.Dequeue();
        }

        return result;
    }

    // Test the solution
    public static void Main()
    {
        int[] arr = { 6, 5, 3, 2, 8, 10, 9 };
        int k = 3;
        int[] sorted = SortKSortedArray(arr, k);
        Console.WriteLine($"Input: [{string.Join(", ", arr)}], k = {k}");
        Console.WriteLine($"Output: [{string.Join(", ", sorted)}]");
    }
}