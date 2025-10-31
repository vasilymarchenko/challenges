using System.Text;
class Solution
{
    /*
     * Keep it simple stupid!
     * Just for passing the challenge in HackerRank.
     * https://www.hackerrank.com/challenges/simple-text-editor/problem
     * 
     * */

    private struct Undo
    {
        public int Type;    // 1 -> append W; 2 -> delete K
        public int K;       // used when Type==2
        public string? W;   // used when Type==1
    }

    static void Main_(String[] args)
    {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */

        int q = int.Parse(Console.ReadLine()!);
        var s = new StringBuilder();
        var undo = new Stack<Undo>();

        for (int i = 0; i < q; i++)
        {
            var parts = Console.ReadLine()!.Split(' ', 2);
            int op = int.Parse(parts[0]);

            switch (op)
            {
                case 1: // append W
                    {
                        string w = parts[1];
                        s.Append(w);
                        undo.Push(new Undo { Type = 2, K = w.Length }); // inverse: delete last |w|
                        break;
                    }
                case 2: // delete k
                    {
                        int k = int.Parse(parts[1]);
                        string deleted = s.ToString(s.Length - k, k);
                        s.Length -= k;
                        undo.Push(new Undo { Type = 1, W = deleted });   // inverse: append deleted
                        break;
                    }
                case 3: // print k-th
                    {
                        int k = int.Parse(parts[1]);
                        Console.WriteLine(s[k - 1]);
                        break;
                    }
                case 4: // undo last 1 or 2
                    {
                        var u = undo.Pop();
                        if (u.Type == 1)      // append back
                            s.Append(u.W);
                        else                  // delete last K
                            s.Length -= u.K;
                        break;
                    }
            }
        }
    }
}