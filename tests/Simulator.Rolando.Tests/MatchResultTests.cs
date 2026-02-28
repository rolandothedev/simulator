using Xunit;
using FluentAssertions;
using Simulator.Rolando.Libs;

namespace Simulator.Rolando.Tests;

public class MatchResultTests
{
    [Fact]
    public void Constructor_SetsGoalsCorrectly()
    {
        // Act
        var result = new MatchResult(3, 2);

        // Assert
        result.GoalsTeamA.Should().Be(3);
        result.GoalsTeamB.Should().Be(2);
    }

    [Fact]
    public void Spread_IsCalculatedCorrectly()
    {
        // Act
        var result = new MatchResult(3, 2);

        // Assert
        result.Spread.Should().Be(1);
    }

    [Fact]
    public void Spread_IsNegativeWhenTeamBWins()
    {
        // Act
        var result = new MatchResult(2, 3);

        // Assert
        result.Spread.Should().Be(-1);
    }

    [Fact]
    public void Spread_IsZeroForDraw()
    {
        // Act
        var result = new MatchResult(2, 2);

        // Assert
        result.Spread.Should().Be(0);
    }

    [Fact]
    public void TotalGoals_IsCalculatedCorrectly()
    {
        // Act
        var result = new MatchResult(3, 2);

        // Assert
        result.TotalGoals.Should().Be(5);
    }

    [Fact]
    public void TotalGoals_IsZeroForScoreless()
    {
        // Act
        var result = new MatchResult(0, 0);

        // Assert
        result.TotalGoals.Should().Be(0);
    }
}