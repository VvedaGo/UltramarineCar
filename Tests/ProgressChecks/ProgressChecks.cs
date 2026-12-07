using System;
using StaticData;

internal sealed class ProgressChecks
{
    private static void Main() => new ProgressChecks().Run();

    private void Run()
    {
        Check("starts empty", () => { var p = new PlayerProgress(); return p.CountCoins == 0 && p.MaxScore == 0; });
        Check("best score does not decrease", () => { var p = new PlayerProgress(); p.RecordScore(20); p.RecordScore(9); return p.MaxScore == 20; });
        Check("coins accumulate", () => { var p = new PlayerProgress(); p.AddCoins(3); p.AddCoins(7); return p.CountCoins == 10; });
        Check("negative credits are ignored", () => { var p = new PlayerProgress(); p.AddCoins(5); p.AddCoins(-10); return p.CountCoins == 5; });
        Check("coin overflow is capped", () => { var p = new PlayerProgress(); p.AddCoins(int.MaxValue); p.AddCoins(1); return p.CountCoins == int.MaxValue; });
        Check("not enough to pay", () => { var p = new PlayerProgress(); p.AddCoins(99); return !p.TrySpendCoins(100) && p.CountCoins == 99; });
        Check("exact price can be paid once", () => { var p = new PlayerProgress(); p.AddCoins(100); return p.TrySpendCoins(100) && !p.TrySpendCoins(100) && p.CountCoins == 0; });
        Check("non-positive charges cannot add credit", () => { var p = new PlayerProgress(); return !p.TrySpendCoins(0) && !p.TrySpendCoins(-1) && p.CountCoins == 0; });
    }

    private void Check(string description, Func<bool> test)
    {
        if (!test())
            throw new InvalidOperationException(description);

        Console.WriteLine($"PASS {description}");
    }
}
