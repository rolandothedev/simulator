namespace Simulator.Rolando.Libs;

public class MatchSimulator
{
    private readonly double _goalsSeedTeamA;
    private readonly double _goalsSeedTeamB;
    private readonly Random _random;

    public MatchSimulator(double goalsSeedTeamA, double goalsSeedTeamB, int? randomSeed = null)
    {
        if (goalsSeedTeamA < 0)
            throw new ArgumentException("Goal seed for Team A must be non-negative", nameof(goalsSeedTeamA));
        if (goalsSeedTeamB < 0)
            throw new ArgumentException("Goal seed for Team B must be non-negative", nameof(goalsSeedTeamB));

        _goalsSeedTeamA = goalsSeedTeamA;
        _goalsSeedTeamB = goalsSeedTeamB;
        _random = randomSeed.HasValue ? new Random(randomSeed.Value) : new Random();
    }

    public MatchResult SimulateMatch()
    {
        var goalsA = GenerateGoalsFromPoisson(_goalsSeedTeamA);
        var goalsB = GenerateGoalsFromPoisson(_goalsSeedTeamB);
        return new MatchResult(goalsA, goalsB);
    }

    public List<MatchResult> SimulateMatches(int runs)
    {
        if (runs <= 0)
            throw new ArgumentException("Number of runs must be positive", nameof(runs));

        var results = new List<MatchResult>(runs);
        for (var i = 0; i < runs; i++)
        {
            results.Add(SimulateMatch());
        }

        return results;
    }

    private int GenerateGoalsFromPoisson(double lambda)
    {
        var l = Math.Exp(-lambda);
        var k = 0;
        var p = 1.0;

        do
        {
            k++;
            p *= _random.NextDouble();
        } while (p > l);

        return k - 1;
    }
}