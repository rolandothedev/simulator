using Simulator.Rolando.Libs;

#region Parse command-line arguments

if (args.Length < 2)
{
    PrintUsage();
    return;
}

if (!double.TryParse(args[0], out var goalsSeedTeamA))
{
    Console.Error.WriteLine($"Error: Invalid goal seed for Team A: '{args[0]}'. Must be a valid number.");
    PrintUsage();
    return;
}

if (!double.TryParse(args[1], out var goalsSeedTeamB))
{
    Console.Error.WriteLine($"Error: Invalid goal seed for Team B: '{args[1]}'. Must be a valid number.");
    PrintUsage();
    return;
}

var runs = 1;
if (args.Length > 2)
{
    if (!int.TryParse(args[2], out runs) || runs <= 0)
    {
        Console.Error.WriteLine($"Error: Invalid number of runs: '{args[2]}'. Must be a positive integer.");
        PrintUsage();
        return;
    }
}

#endregion

try
{
    // Create simulator and run matches
    var simulator = new MatchSimulator(goalsSeedTeamA, goalsSeedTeamB);
    var results = simulator.SimulateMatches(runs);

    // Display results
    Console.WriteLine("Soccer Match Simulator Results");
    Console.WriteLine($"Team A Goal Seed: {goalsSeedTeamA}, Team B Goal Seed: {goalsSeedTeamB}");
    Console.WriteLine($"Simulations: {runs}");
    Console.WriteLine(new string('-', 60));
    Console.WriteLine($"{"Team A",8} | {"Team B",8} | {"Spread",8} | {"Total",8}");
    Console.WriteLine(new string('-', 60));

    foreach (var result in results)
    {
        Console.WriteLine($"{result.GoalsTeamA,8} | {result.GoalsTeamB,8} | {result.Spread,8} | {result.TotalGoals,8}");
    }

    Console.WriteLine(new string('-', 60));

    // Calculate and display summary statistics
    if (results.Count > 0)
    {
        var avgTeamA = results.Average(r => r.GoalsTeamA);
        var avgTeamB = results.Average(r => r.GoalsTeamB);
        var avgSpread = results.Average(r => r.Spread);
        var avgTotal = results.Average(r => r.TotalGoals);

        Console.WriteLine($"{avgTeamA,8:F2} | {avgTeamB,8:F2} | {avgSpread,8:F2} | {avgTotal,8:F2}");
        Console.WriteLine(new string('-', 60));
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    PrintUsage();
}

return;

void PrintUsage()
{
    Console.WriteLine("\nUsage: dotnet run <goalsSeedTeamA> <goalsSeedTeamB> [runs]");
    Console.WriteLine("\nArguments:");
    Console.WriteLine("  goalsSeedTeamA    Expected goals for Team A (non-negative number)");
    Console.WriteLine("  goalsSeedTeamB    Expected goals for Team B (non-negative number)");
    Console.WriteLine("  runs              Number of simulations to run (default: 1)");
    Console.WriteLine("\nExample:");
    Console.WriteLine("  dotnet run 2 3");
    Console.WriteLine("  dotnet run 1 5 100");
}