# Technical Assessment – Soccer Match Simulator

## Description
Build a basic soccer match simulator using a Monte Carlo approach.
The simulator must model a single full soccer match of 90 minutes and produce a final result
based on simulated match events.

The simulation focuses exclusively on goal scoring.

Using the input parameters described below, the simulator must generate a final match score
for both teams.

Based on the final score, the simulator must also compute and present:
- The match spread
- The match total goals

No additional event types, external data sources, or user interface are required.

## Inputs
The simulator must accept the following input values:
### Goal Seeds (Team Strength Parameters)
- goalsSeedTeamA
- goalsSeedTeamB

These values represent each team’s relative ability or likelihood to score goals during the
match.

## Outputs
After simulating a full 90-minute match, the simulator must output:

Final Score
- Goals scored by Team A 
- Goals scored by Team B

For each simulation made, for example if you did 1000 sims on the same seeds, you would get
1000 rows, each with a count of goals for Team A and Team B.