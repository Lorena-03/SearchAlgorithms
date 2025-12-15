using System;

public class SearchAlgorithms
{
    // --- 1. Linear Search (Sequential Search) ---
    /// <summary>
    /// Searches for a target value sequentially in an array.
    /// Works on unsorted arrays.
    /// </summary>
    /// <param name="arr">The array to search.</param>
    /// <param name="target">The value to find.</param>
    /// <returns>The index of the target if found; otherwise, -1.</returns>
    public static int LinearSearch(int[] arr, int target)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == target)
            {
                return i; // Target found at index i
            }
        }
        return -1; // Target not found
    }

    // --- 2. Binary Search (Requires Sorted Array) ---
    /// <summary>
    /// Searches for a target value using the Divide and Conquer method.
    /// REQUIRES the array to be sorted.
    /// </summary>
    /// <param name="arr">The sorted array to search.</param>
    /// <param name="target">The value to find.</param>
    /// <returns>The index of the target if found; otherwise, -1.</returns>
    public static int BinarySearch(int[] arr, int target)
    {
        int low = 0;
        int high = arr.Length - 1;

        while (low <= high)
        {
            int mid = low + (high - low) / 2; // Avoids potential integer overflow

            if (arr[mid] == target)
            {
                return mid; // Target found
            }
            else if (arr[mid] < target)
            {
                low = mid + 1; // Target is in the upper half
            }
            else
            {
                high = mid - 1; // Target is in the lower half
            }
        }
        return -1; // Target not found
    }

    // --- 3. Jump Search (Requires Sorted Array) ---
    /// <summary>
    /// Searches for a target value by jumping fixed steps, then performing a linear search.
    /// REQUIRES the array to be sorted. Good for large arrays.
    /// </summary>
    /// <param name="arr">The sorted array to search.</param>
    /// <param name="target">The value to find.</param>
    /// <returns>The index of the target if found; otherwise, -1.</returns>
    public static int JumpSearch(int[] arr, int target)
    {
        int n = arr.Length;
        // Optimal block size is sqrt(n)
        int step = (int)Math.Floor(Math.Sqrt(n));

        // Find the block where the target might be
        int prev = 0;
        while (arr[Math.Min(step, n) - 1] < target)
        {
            prev = step;
            step += (int)Math.Floor(Math.Sqrt(n));
            if (prev >= n)
            {
                return -1; // Block end exceeds array end, target not found
            }
        }

        // Perform linear search in the identified block
        while (arr[prev] < target)
        {
            prev++;
            // If we reached the next block or the end of the array, the element is not present
            if (prev == Math.Min(step, n))
            {
                return -1;
            }
        }

        // Check if the element at 'prev' is the target
        if (arr[prev] == target)
        {
            return prev;
        }

        return -1; // Target not found
    }

    // --- Main Execution Method ---
    public static void Main(string[] args)
    {
        // Sample data for searching. Binary and Jump Search require a sorted array.
        int[] sortedArray = { 2, 5, 8, 12, 16, 23, 38, 56, 72, 91 };
        int[] unsortedArray = { 5, 16, 2, 38, 91, 72, 8, 12, 23, 56 };
        int targetValue = 23;
        int notFoundValue = 99;

        Console.WriteLine("--- Search Algorithm Demonstrations ---");
        Console.WriteLine($"Array used (Sorted): [{string.Join(", ", sortedArray)}]");
        Console.WriteLine($"Array used (Unsorted): [{string.Join(", ", unsortedArray)}]");
        Console.WriteLine($"Target Value: {targetValue}\n");

        // 1. Linear Search Demonstration
        Console.WriteLine("## 1. Linear Search (on Unsorted Array)");
        int linearResult = LinearSearch(unsortedArray, targetValue);
        DisplayResult("Linear Search", linearResult, targetValue);

        int linearNotFound = LinearSearch(unsortedArray, notFoundValue);
        DisplayResult("Linear Search", linearNotFound, notFoundValue);

        Console.WriteLine("\n-------------------------------------\n");

        // 2. Binary Search Demonstration
        Console.WriteLine("## 2. Binary Search (on Sorted Array)");
        int binaryResult = BinarySearch(sortedArray, targetValue);
        DisplayResult("Binary Search", binaryResult, targetValue);

        int binaryNotFound = BinarySearch(sortedArray, notFoundValue);
        DisplayResult("Binary Search", binaryNotFound, notFoundValue);

        Console.WriteLine("\n-------------------------------------\n");

        // 3. Jump Search Demonstration
        Console.WriteLine("## 3. Jump Search (on Sorted Array)");
        int jumpResult = JumpSearch(sortedArray, targetValue);
        DisplayResult("Jump Search", jumpResult, targetValue);

        int jumpNotFound = JumpSearch(sortedArray, notFoundValue);
        DisplayResult("Jump Search", jumpNotFound, notFoundValue);

        Console.ReadKey(); // Keep the console window open
    }

    /// <summary>
    /// Helper method to display the search results consistently.
    /// </summary>
    private static void DisplayResult(string algorithmName, int index, int value)
    {
        if (index != -1)
        {
            Console.WriteLine($"{algorithmName}: Found value {value} at index {index}.");
        }
        else
        {
            Console.WriteLine($"{algorithmName}: Value {value} not found.");
        }
    }
}