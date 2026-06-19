
namespace RhymeContest.Module.Services.Live;

public class KarmaCalculator
{
    public double Calculate(int baseValue, int reputation)
    {
        var factor =
            reputation < 10 ? 0.5 :
            reputation < 100 ? 1.0 :
            reputation < 1000 ? 1.5 :
            2.0;

        return baseValue * factor;
    }
}
