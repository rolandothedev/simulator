using Xunit;
using FluentAssertions;
using Simulator.Rolando.Libs;

namespace Simulator.Rolando.Tests;

public class MatchSimulatorTests
{
    [Fact]
    public void SimulateMatch_WithValidSeeds_ReturnsMatchResult()
    {
        // Arrange
        var simulator = new MatchSimulator(1.5, 1.2);

        // Act
        var result = simulator.SimulateMatch();

        // Assert
        result.GoalsTeamA.Should().BeGreaterThanOrEqualTo(0);
        result.GoalsTeamB.Should().BeGreaterThanOrEqualTo(0);
    }

    [Fact]
    public void SimulateMatch_WithZeroSeeds_ProducesZeroGoals()
    {
        // Arrange
        var simulator = new MatchSimulator(0.0, 0.0, randomSeed: 1);

        // Act
        var result = simulator.SimulateMatch();

        // Assert
        result.GoalsTeamA.Should().Be(0);
        result.GoalsTeamB.Should().Be(0);
    }


    [Fact]
    public void SimulateMatches_WithPositiveRuns_ReturnsCorrectCount()
    {
        // Arrange
        var simulator = new MatchSimulator(1.5, 1.2);
        const int runs = 100;

        // Act
        var results = simulator.SimulateMatches(runs);

        // Assert
        results.Should().HaveCount(runs);
    }

    [Fact]
    public void SimulateMatches_WithDeterministicSeed_ProducesDeterministicResults()
    {
        // Arrange
        const int randomSeed = 999;
        var simulator1 = new MatchSimulator(1.5, 1.2, randomSeed);
        var simulator2 = new MatchSimulator(1.5, 1.2, randomSeed);

        // Act
        var results1 = simulator1.SimulateMatches(10);
        var results2 = simulator2.SimulateMatches(10);

        // Assert
        results1.Should().HaveSameCount(results2);
        for (var i = 0; i < results1.Count; i++)
        {
            results1[i].GoalsTeamA.Should().Be(results2[i].GoalsTeamA);
            results1[i].GoalsTeamB.Should().Be(results2[i].GoalsTeamB);
        }
    }

    [Fact]
    public void SimulateMatches_HighSeeds_ProducesReasonableGoalCounts()
    {
        // Arrange - Test with high seeds
        var simulator = new MatchSimulator(5.0, 4.0, randomSeed: 42);

        // Act
        var results = simulator.SimulateMatches(100);

        // Assert
        var avgTeamA = results.Average(r => r.GoalsTeamA);
        var avgTeamB = results.Average(r => r.GoalsTeamB);

        // Should be roughly around the seed values (Poisson mean)
        avgTeamA.Should().BeGreaterThan(3.0).And.BeLessThan(7.0);
        avgTeamB.Should().BeGreaterThan(2.0).And.BeLessThan(6.0);
    }

    [Fact]
    public void SimulateMatches_WithZeroRuns_ThrowsException()
    {
        // Arrange
        var simulator = new MatchSimulator(1.5, 1.2);

        // Act & Assert
        simulator.Invoking(s => s.SimulateMatches(0))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void SimulateMatches_WithNegativeRuns_ThrowsException()
    {
        // Arrange
        var simulator = new MatchSimulator(1.5, 1.2);

        // Act & Assert
        simulator.Invoking(s => s.SimulateMatches(-5))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_WithNegativeGoalSeedTeamA_ThrowsException()
    {
        // Act & Assert
        FluentActions.Invoking(() => new MatchSimulator(-1.0, 1.5))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Constructor_WithNegativeGoalSeedTeamB_ThrowsException()
    {
        // Act & Assert
        FluentActions.Invoking(() => new MatchSimulator(1.5, -1.0))
            .Should().Throw<ArgumentException>();
    }
}