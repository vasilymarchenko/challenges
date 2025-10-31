namespace HackerRank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //var matrix = Utils.GetRandomIntMatrix(6, 6, -9, 9);
            //Utils.PrintIntMatrix(matrix);
            //Challenges.HourglassSum.Calculate(matrix);

            //DetectNonAsciiChars();
        }

        private static void DetectNonAsciiChars()
        {
            string path = "C:\\Work\\Personal\\HackerRank\\HackerRank\\Challenges\\TextEditor2.cs";
            var text = File.ReadAllText(path);

            int line = 1, col = 1;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '\n')
                {
                    line++;
                    col = 1;
                    continue;
                }

                if (c > 127)
                {
                    Console.WriteLine($"Non-ASCII char '{c}' (U+{(int)c:X4}) at line {line}, col {col}, position {i}");
                }

                col++;
            }
        }
    }
}
