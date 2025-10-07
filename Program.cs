using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Security.Cryptography.X509Certificates;

namespace Assignment7._2._3
{
    internal class Program
    {
        static Dictionary<char, int> CountFrequencies(string word)
        {
            char[] chars = word.ToCharArray();
            Dictionary<char, int> dict = new Dictionary<char, int>();
            foreach (char item in chars)
            {
                if (dict.ContainsKey(item))
                    dict[item]++;
                else
                    dict[item] = 1;
            }
            return dict;
        }

        static bool IsAnagramDictionary(string str1, string str2)
        {
            if (str1.Length != str2.Length)
                return false;

            var stopwatch = Stopwatch.StartNew();
            stopwatch.Start();

            Dictionary<char, int> keyValuePairs1 = CountFrequencies(str1);
            Dictionary<char, int> keyValuePairs2 = CountFrequencies(str2);
            if (keyValuePairs1.OrderBy(kv => kv.Key).SequenceEqual(keyValuePairs2.OrderBy(kv => kv.Key)))
            {
                stopwatch.Stop();
                Console.WriteLine($"Dictionary elapsed time {stopwatch.ElapsedMilliseconds}");
                return true;
            }

            else
            {
                stopwatch.Stop();
                Console.WriteLine($"Dictionary elapsed time {stopwatch.ElapsedMilliseconds}");
                return false;
            }
        }

        static bool IsAnagramSort(string str1, string str2)
        {
            if (str1.Length != str2.Length)
                return false;

            var stopwatch = new Stopwatch();
            stopwatch.Start();

            char[] chars1 = str1.ToCharArray();
            char[] chars2 = str2.ToCharArray();
            Array.Sort(chars1);
            Array.Sort(chars2);
            string newString1 = new string(chars1);
            string newString2 = new string(chars2);

            if (newString1 == newString2)
            {
                stopwatch.Stop();
                Console.WriteLine($"Sort elapsed time {stopwatch.ElapsedMilliseconds}");
                return true;
            }
            else
            {
                stopwatch.Stop();
                Console.WriteLine($"Sort elapsed time {stopwatch.ElapsedMilliseconds}");
                return false;
            }
        }
        static void Main(string[] args)
        {
            string word1 = "anagram";
            string word2 = "nagaram";
            Console.WriteLine("This is the dictionary comparison.");
            if (IsAnagramDictionary(word1, word2))
                Console.WriteLine($"{word1} and {word2} are anagrams.");
            else
                Console.WriteLine($"{word1} and {word2} are NOT anagrams.");

            Console.WriteLine("\n\n\nThis is the Sort comparison.");
            if (IsAnagramSort(word1, word2))
                Console.WriteLine($"{word1} and {word2} are anagrams.");
            else
                Console.WriteLine($"{word1} and {word2} are NOT anagrams.");
        }
    }
}
