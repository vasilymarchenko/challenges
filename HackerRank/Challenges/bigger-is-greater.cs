namespace HackerRank.Challenges
{
    class Solution_1
    {
        public static string biggerIsGreater(string w)
        {
            char[] chars = w.ToCharArray();

            // Step 1: Find the rightmost character that is smaller than its next character
            int i = chars.Length - 2;
            while (i >= 0 && chars[i] >= chars[i + 1])
            {
                i--;
            }

            // If no such character exists, no greater permutation is possible
            if (i < 0)
            {
                return "no answer";
            }

            // Step 2: Find the smallest character to the right of i that is greater than chars[i]
            int j = chars.Length - 1;
            while (chars[j] <= chars[i])
            {
                j--;
            }

            // Step 3: Swap chars[i] and chars[j]
            Swap(chars, i, j);

            // Step 4: Reverse the substring after position i
            Reverse(chars, i + 1, chars.Length - 1);

            return new string(chars);
        }

        static void Swap(char[] arr, int i, int j)
        {
            char temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }

        static void Reverse(char[] arr, int start, int end)
        {
            while (start < end)
            {
                Swap(arr, start, end);
                start++;
                end--;
            }
        }

        static void Main(string[] args)
        {
            int T = Convert.ToInt32(Console.ReadLine());

            for (int t = 0; t < T; t++)
            {
                string w = Console.ReadLine();
                Console.WriteLine(biggerIsGreater(w));
            }
        }
    }
}
