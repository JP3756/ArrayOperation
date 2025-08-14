using System;
using ConsoleApp.Operations;

namespace ConsoleApp
{
    class Program
    {
        static void Main()
        {
            var arrOps = new ArrayManipulator();
            var searcher = new Searcher();
            var reverser = new StringReverser();
            var counter = new WordCounter();

            // Activity 1: Array Manipulation
            int[] arr = { 10, 3, 5, 29, 7 };
            Console.WriteLine("Array: " + string.Join(", ", arr));
            Console.WriteLine("Largest: " + arrOps.FindMax(arr));
            arrOps.ReverseInPlace(arr);
            Console.WriteLine("Reversed: " + string.Join(", ", arr));

            // Activity 2: Linear Search
            Console.Write("\nSearch for number: ");
            if (int.TryParse(Console.ReadLine(), out int target))
            {
                int idx = searcher.LinearSearch(arr, target);
                Console.WriteLine(idx >= 0 ? $"Found at index {idx}" : "Not found (-1)");
            }

            // Activity 3: String Reversal
            Console.Write("\nEnter a word: ");
            string word = Console.ReadLine();
            Console.WriteLine($"Original: {word} | Reversed: {reverser.Reverse(word)}");

            // Activity 4: Word Count
            Console.Write("\nEnter a sentence: ");
            string sentence = Console.ReadLine();
            Console.WriteLine($"Word count: {counter.CountWords(sentence)}");
        }
    }
}
