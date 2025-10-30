namespace HackerRank.Challenges
{
    internal static class SparseArrays
    {
        // https://www.hackerrank.com/challenges/sparse-arrays/problem
        //There is a collection of input strings and a collection of query strings.
        //For each query string, determine how many times it occurs in the list of input strings.
        //Return an array of the results.

        // Option 1: Using yield return and returning IEnumerable<int>
        public static IEnumerable<int> matchingStrings(List<string> stringList, List<string> queries)
        {
            foreach (var query in queries)
            {
                int count = stringList.Count(s => s == query);
                yield return count;
            }
        }

        // Option 2: Returning List<int>
        public static List<int> matchingStrings_List(List<string> stringList, List<string> queries)
        {
            return queries
                .Select(query => stringList.Count(s => s == query))
                .ToList();

            // Alternatively (c# 12):
            // return [.. queries.Select(query => stringList.Count(s => s == query))];
        }

        // Option 3: Using Dictionary for better performance on large inputs
        public static List<int> matchingStrings_Dict(List<string> stringList, List<string> queries)
        {
            // Why it’s faster?
            // Build counts once: O(N)
            // Answer each query with a hash lookup: O(1) average → O(Q)
            // Total: O(N + Q) vs O(N·Q)

            var comparer = StringComparer.OrdinalIgnoreCase;
            var frequencyMap = new Dictionary<string, int>(stringList.Count, comparer);

            foreach (var s in stringList)
            {
                if (!frequencyMap.TryAdd(s, 1))
                    frequencyMap[s]++;
            }

            var results = new List<int>(queries.Count);
            foreach (var q in queries)
                results.Add(frequencyMap.TryGetValue(q, out var c) ? c : 0);

            return results;
        }
    }
}
