namespace Simulator.Rolando.Libs;

public readonly struct MatchResult(int goalsTeamA, int goalsTeamB)
{
    public int GoalsTeamA { get; } = goalsTeamA;
    
    public int GoalsTeamB { get; } = goalsTeamB;

    public int Spread => GoalsTeamA - GoalsTeamB;
    
    public int TotalGoals => GoalsTeamA + GoalsTeamB;
}

