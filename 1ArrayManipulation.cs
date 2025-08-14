using System;

namespace ConsoleApp.Operations
{
    public class ArrayManipulator
    {
        public int FindMax(int[] arr)
        {
            if (arr == null || arr.Length == 0)
                throw new ArgumentException("Array must not be empty.");
            int max = arr[0];
            foreach (int v in arr)
                if (v > max) max = v;
            return max;
        }

        public void ReverseInPlace(int[] arr)
        {
            if (arr == null) return;
            int start = 0, end = arr.Length - 1;
            while (start < end)
            {
                int tmp = arr[start];
                arr[start++] = arr[end];
                arr[end--] = tmp;
            }
        }
    }
}
