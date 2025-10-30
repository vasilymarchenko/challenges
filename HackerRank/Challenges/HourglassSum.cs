namespace HackerRank.Challenges
{
    internal class HourglassSum
    {
        public static int Calculate(List<List<int>> arr)
        {
            //https://www.hackerrank.com/challenges/2d-array/problem

            int maxHourglassSum = int.MinValue;

            // Consider there is NOT jagged array
            // Consider that its dimentions are equal. Kinda 6x6
            int arrSize = arr.Count;

            //We are looking for hourglass shapes 3x3
            //  a b c
            //    d
            //  e f g
            int hourglassSize = 3;

            for (int x = 0; x + hourglassSize <= arrSize; x++)
            {
                for (int y = 0; y + hourglassSize <= arrSize; y++)
                {
                    int currentSum =
                        arr[x][y] + arr[x][y + 1] + arr[x][y + 2] +
                        arr[x + 1][y + 1] +
                        arr[x + 2][y] + arr[x + 2][y + 1] + arr[x + 2][y + 2];

                    maxHourglassSum = Math.Max(maxHourglassSum, currentSum);
                }
            }

            return maxHourglassSum;
        }
    }
}
