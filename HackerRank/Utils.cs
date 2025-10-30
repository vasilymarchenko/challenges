namespace HackerRank
{
    public static class Utils
    {

        public static int GetRandomInt(int min, int max)
        {
            return Random.Shared.Next(min, max + 1);
        }

        public static List<int> GetRandomIntList(int size, int min, int max)
        {
            var list = new List<int>(size);
            for (int i = 0; i < size; i++)
            {
                list.Add(GetRandomInt(min, max));
            }
            return list;
        }

        public static List<List<int>> GetRandomIntMatrix(int rows, int cols, int min, int max)
        {
            var matrix = new List<List<int>>(rows);
            for (int i = 0; i < rows; i++)
            {
                matrix.Add(GetRandomIntList(cols, min, max));
            }
            return matrix;
        }

        public static void PrintIntMatrix(List<List<int>> matrix)
        {
            foreach (var row in matrix)
            {
                Console.WriteLine(string.Join(" ", row));
            }
        }

    }
}
