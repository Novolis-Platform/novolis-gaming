namespace Novolis.Game.Sudoku;

/// <summary>
/// Deterministic complete-grid and clue-removal generator. Every accepted
/// removal is checked with a two-solution bound so returned puzzles are unique.
/// </summary>
public sealed class SudokuGenerator
{
    private readonly SudokuGeneratorCore _core;
    private readonly SudokuDifficultyAnalyzer _analyzer;

    /// <summary>Creates a generator for a ruleset.</summary>
    public SudokuGenerator(SudokuRuleSet? ruleset = null)
    {
        Ruleset = ruleset ?? ClassicSudokuRuleSet.Default;
        _core = new SudokuGeneratorCore(Ruleset);
        _analyzer = new SudokuDifficultyAnalyzer(Ruleset);
    }

    /// <summary>Rules used for complete grids and uniqueness checks.</summary>
    public SudokuRuleSet Ruleset { get; }

    /// <summary>Generates a game for a difficulty band.</summary>
    public SudokuGeneratedGame Generate(
        ulong seed,
        SudokuDifficulty difficulty = SudokuDifficulty.Medium,
        SudokuGenerationOptions? options = null)
    {
        var selectedOptions = options ?? new SudokuGenerationOptions();
        var profile = options is null
            ? SudokuDifficultyProfile.For(difficulty)
            : selectedOptions.Profile;
        var maximumAttempts = System.Math.Max(1, selectedOptions.MaximumAttempts);

        var game = SudokuGeneratorAttemptLoop.Run(
            seed,
            profile,
            selectedOptions,
            _core,
            _analyzer,
            maximumAttempts);

        if (!selectedOptions.RequireProfileMatch || game.Difficulty.Matches(profile))
            return game;

        throw new InvalidOperationException(
            $"Could not generate a {profile.Difficulty} Sudoku puzzle within "
            + $"{maximumAttempts} attempts.");
    }
}