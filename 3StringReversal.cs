using System;

namespace ConsoleApp.Operations
{
    public class StringReverser
    {
        public string Reverse(string s)
        {
            if (s == null) return null;
            char[] chars = s.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }
    }
}
