using System.Text;

namespace HackerRank.Challenges.TextEditor3
{
    /*
     * Another version of simple-text-editor.
     * Keep it simple, but extensible with delegates
     * https://www.hackerrank.com/challenges/simple-text-editor/problem
     * 
     */

    class Solution
    {
        // One unified record describing an operation
        record OpSpec(
            Func<string, object> Parse,                    // parse tail string - payload
            Func<object, StringBuilder, object?> Apply,    // apply payload - return undo token (if any)
            Action<object?, StringBuilder> Undo            // undo using token
        );

        static void Main(String[] args)
        {
            // Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution //
            // --- Operation registry ---
            var specs = new Dictionary<int, OpSpec>
            {
                // 1 W  - append W
                [1] = new OpSpec(
                    Parse: raw => raw,
                    Apply: (payload, sb) =>
                    {
                        string w = (string)payload;
                        sb.Append(w);
                        return w.Length; // undo token = how many chars to remove
                    },
                    Undo: (token, sb) =>
                    {
                        sb.Length -= (int)token!;
                    }
                ),

                // 2 k  - delete last k
                [2] = new OpSpec(
                    Parse: raw => int.Parse(raw),
                    Apply: (payload, sb) =>
                    {
                        int k = (int)payload;
                        string deleted = sb.ToString(sb.Length - k, k);
                        sb.Length -= k;
                        return deleted; // undo token = deleted string to re-append
                    },
                    Undo: (token, sb) =>
                    {
                        sb.Append((string)token!);
                    }
                ),

                // 3 k  - print k-th
                [3] = new OpSpec(
                    Parse: raw => int.Parse(raw),
                    Apply: (payload, sb) =>
                    {
                        int k = (int)payload;
                        Console.WriteLine(sb[k - 1]);
                        return null; // nothing to undo
                    },
                    Undo: (_, _) => { } // no-op
                )
            };


            int q = int.Parse(Console.ReadLine()!);
            var sb = new StringBuilder();
            var undo = new Stack<(OpSpec spec, object? token)>();

            for (int i = 0; i < q; i++)
            {
                var parts = Console.ReadLine()!.Split(' ', 2);
                int opCode = int.Parse(parts[0]);
                string tail = parts.Length > 1 ? parts[1] : "";

                if (opCode == 4)
                {
                    if (undo.TryPop(out var u))
                    {
                        u.spec.Undo(u.token, sb);
                    }
                    continue;
                }

                var spec = specs[opCode];
                var payload = spec.Parse(tail);
                var undoToken = spec.Apply(payload, sb);
                if (undoToken != null)
                {
                    undo.Push((spec, undoToken));
                }
            }
        }
    }
}
