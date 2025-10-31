using System.Text;

namespace HackerRank.Challenges
{
    /*
     * Improved version of simple-text-editor.
     * Keep it simple, but extensible.
     * https://www.hackerrank.com/challenges/simple-text-editor/problem
     * 
     */

    class Solution
    {
        static void Main_(String[] args)
        {
            // Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution //
            var specs = new Dictionary<int, IOperationSpec>
            {
                [1] = new AppendOp(),
                [2] = new DeleteOp(),
                [3] = new PrintOp()
            };

            int q = int.Parse(Console.ReadLine()!);
            var sb = new StringBuilder();
            var undo = new Stack<(IOperationSpec spec, object? token)>();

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
                if (undoToken != null) undo.Push((spec, undoToken));
            }

        }
    }
}

interface IOperationSpec
{
    int Code { get; }
    object Parse(string raw);                     // parse payload from the line's tail
    object? Apply(object payload, StringBuilder s); // returns undo undoToken (if any)
    void Undo(object? undoToken, StringBuilder s);
}

abstract class OperationSpec<TPayload, TUndo> : IOperationSpec
{
    public abstract int Code { get; }
    public abstract TPayload ParseTyped(string raw);
    public abstract TUndo ApplyTyped(TPayload payload, StringBuilder s);
    public abstract void UndoTyped(TUndo undo, StringBuilder s);

    public object Parse(string raw) => ParseTyped(raw)!;
    public object? Apply(object payload, StringBuilder s) => ApplyTyped((TPayload)payload, s)!;
    public void Undo(object? undoToken, StringBuilder s) => UndoTyped((TUndo)undoToken!, s);
}

// 1 W  -> append W
sealed class AppendOp : OperationSpec<string, int>
{
    public override int Code => 1;
    public override string ParseTyped(string raw) => raw; // already the string
    public override int ApplyTyped(string w, StringBuilder s)
    {
        s.Append(w);
        return w.Length; // undo undoToken = how many chars to delete
    }
    public override void UndoTyped(int k, StringBuilder s) => s.Length -= k;
}

// 2 k  -> delete last k
sealed class DeleteOp : OperationSpec<int, string>
{
    public override int Code => 2;
    public override int ParseTyped(string raw) => int.Parse(raw);
    public override string ApplyTyped(int k, StringBuilder s)
    {
        string deleted = s.ToString(s.Length - k, k);
        s.Length -= k;
        return deleted; // undo undoToken = deleted text to re-append
    }
    public override void UndoTyped(string w, StringBuilder s) => s.Append(w);
}

// 3 k  -> print k-th (no undo)
sealed class PrintOp : OperationSpec<int, object?>
{
    public override int Code => 3;
    public override int ParseTyped(string raw) => int.Parse(raw);
    public override object? ApplyTyped(int k, StringBuilder s)
    {
        Console.WriteLine(s[k - 1]);
        return null;
    }
    public override void UndoTyped(object? _, StringBuilder __) { }
}