using System;

namespace ConsoleApp.Operations
{
    public class WordCounter
    {
        public int CountWords(string sentence)
        {
            if (string.IsNullOrWhiteSpace(sentence)) return 0;
            var words = sentence.Trim()
                                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }
    }
}
