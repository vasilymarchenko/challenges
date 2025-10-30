namespace HackerRank.Challenges
{
    internal class DynamicArray
    {
        // https://www.hackerrank.com/challenges/dynamic-array/problem

        private static List<List<int>> arr = [];
        private static int lastAnswer = 0;

        private static void Query1(int x, int y)
        {
            int idx = (x ^ lastAnswer) % arr.Count;
            arr[idx].Add(y);
        }

        private static int Query2(int x, int y)
        {
            int idx = (x ^ lastAnswer) % arr.Count;
            lastAnswer = arr[idx][y % arr[idx].Count];
            return lastAnswer;
        }

        public static List<int> dynamicArray(int n, List<List<int>> queries)
        {
            arr = Enumerable.Range(0, n).Select(_ => new List<int>()).ToList();
            List<int> results = new List<int>();

            var queryHandlers = new Dictionary<int, Action<int, int>>
            {
                { 1, Query1 },
                { 2, (x, y) => results.Add(Query2(x, y)) }
            };

            foreach (var query in queries)
            {
                queryHandlers[query[0]](query[1], query[2]);
            }

            return results;
        }
    }
}
