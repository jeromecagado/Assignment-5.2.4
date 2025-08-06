namespace Assignment_5._2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = "ADA";
            string input2 = "RACECAR";
            int l = 0;
            int r = input.Length - 1;
            Console.WriteLine($"{input} is {(IsPalindrome(input, l, r) ? "a palindrome" : "not a palindrome")}");
        }

        static bool IsPalindrome(string word, int L, int R)
        {
            if (L >= R)
            {
                return true;
            }

            if (word[L] != word[R]) return false;

            return IsPalindrome(word, L + 1, R - 1);
        }
    }
}
