using System;

namespace QuickSortWithRecurrsion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arrNums = { 10, 22, -2344, -234, 0, 99, 88, 43945, 24, 3403484, 4445, 4444, 50 };
            string[] arrNames = { "Joe", "Huntley", "Quagmire" , "Peorad" };

            Console.WriteLine("Original array:");
            PrintArray(arrNums);
            PrintArray(arrNames);

            QuickSort(arrNums);
            QuickSort(arrNames);

            Console.WriteLine("Sorted array:");
            PrintArray(arrNums);
            PrintArray(arrNames);
        }

        // Simplified method: only pass the array
        static void QuickSort<T>(T[] array) where T : IComparable<T>
        {
            QuickSort(array, 0, array.Length - 1);
        }

        // Recursive QuickSort
        static void QuickSort<T>(T[] array, int left, int right) where T : IComparable<T>
        {
            if (left < right)
            {
                int pivotIndex = Partition(array, left, right);
                QuickSort(array, left, pivotIndex - 1);   // Left side
                QuickSort(array, pivotIndex + 1, right); // Right side
            }
        }

        // Partition function
        static int Partition<T>(T[] array, int left, int right) where T : IComparable<T>
        {
            T pivot = array[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (array[j].CompareTo(pivot) < 0)
                {
                    i++;
                    Swap(array, i, j);
                }
            }

            Swap(array, i + 1, right);
            return i + 1;
        }

        // Swap function
        static void Swap<T>(T[] array, int a, int b)
        {
            T temp = array[a];
            array[a] = array[b];
            array[b] = temp;
        }

        // Print function
        static void PrintArray<T>(T[] array)
        {
            Console.WriteLine(string.Join(", ", array));
        }
    }
}
