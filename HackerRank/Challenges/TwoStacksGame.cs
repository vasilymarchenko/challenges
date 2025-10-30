namespace HackerRank.Challenges
{
    internal class TwoStacksGame
    {
        /*
         * https://www.hackerrank.com/challenges/game-of-two-stacks/problem
         *
         * The function is expected to return an INTEGER.
         * The function accepts following parameters:
         *  1. INTEGER maxSum
         *  2. INTEGER_ARRAY a
         *  3. INTEGER_ARRAY b
         */

        public static int twoStacks(int maxSum, List<int> a, List<int> b)
        {
            int maxCount = 0;
            int sumFromA = 0;

            // Try 0, 1, 2, ..., a.Length elements from A
            for (int i = 0; i <= a.Count; i++)
            {
                // Calculate sum if taking i elements from A
                if (i > 0)
                {
                    sumFromA += a[i - 1];
                    if (sumFromA > maxSum) break;
                }

                // Greedily take from B with remaining budget
                int remaining = maxSum - sumFromA;
                int countFromB = 0;
                int sumFromB = 0;

                for (int j = 0; j < b.Count; j++)
                {
                    if (sumFromB + b[j] <= remaining)
                    {
                        sumFromB += b[j];
                        countFromB++;
                    }
                    else
                    {
                        break;
                    }
                }

                maxCount = Math.Max(maxCount, i + countFromB);
            }

            return maxCount;
        }


        /*
         Key Optimizations

        1. Start with max from A: Take as many as possible from A first
        2. Two-pointer technique: As you add from B, remove from A only when needed
        3. Single pass: Instead of recalculating sums for each split, we incrementally adjust

        Time Complexity
        - Old approach: O(n × m) - for each element from A, scan all of B
        - New approach: O(n + m) - single pass through each array
        */

        public static int TwoStacksFast(int maxSum, List<int> a, List<int> b)
        {
            int maxCount = 0;

            // First, take as many as possible from stack A
            int sumFromA = 0;
            int countFromA = 0;

            for (int i = 0; i < a.Count && sumFromA + a[i] <= maxSum; i++)
            {
                sumFromA += a[i];
                countFromA++;
            }

            maxCount = countFromA;

            // Now, try removing from A and adding from B
            int sumFromB = 0;
            int countFromB = 0;

            for (int j = 0; j < b.Count; j++)
            {
                sumFromB += b[j];
                countFromB++;

                // Remove elements from A until sum is valid
                while (sumFromA + sumFromB > maxSum && countFromA > 0)
                {
                    countFromA--;
                    sumFromA -= a[countFromA];
                }

                // Check if current combination is valid
                if (sumFromA + sumFromB <= maxSum)
                {
                    maxCount = Math.Max(maxCount, countFromA + countFromB);
                }
            }

            return maxCount;
        }
    }
}
