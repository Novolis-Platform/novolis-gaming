using Novolis.Game.Procedural;

namespace Novolis.Game.Sudoku;

internal static class SudokuGeneratorAttemptLoop
{
    public static SudokuGeneratedGame Run(
        ulong seed,
        SudokuDifficultyProfile profile,
        SudokuGenerationOptions options,
        SudokuGeneratorCore core,
        SudokuDifficultyAnalyzer analyzer,
        int maximumAttempts)
    {
        SudokuGeneratedGame? last = null;
        for (var attempt = 1; attempt <= maximumAttempts; attempt++)
        {
            var attemptSeed = SeededRng.Mix(seed, attempt, (long)profile.Difficulty);
            var rng = new SeededRng(attemptSeed);
            var solution = core.GenerateCompleteGrid(ref rng);
            var puzzle = SudokuGeneratorCarving.Carve(
                solution,
                ref rng,
                profile,
                options,
                core.Solver);
            var report = analyzer.Analyze(puzzle);
            last = new SudokuGeneratedGame
            {
                Seed = seed,
                Puzzle = puzzle,
                Solution = solution,
                Difficulty = report,
                GenerationAttempt = attempt,
            };

            if (report.Matches(profile))
                return last;
        }

        return last
            ?? throw new InvalidOperationException("Sudoku generation produced no attempt.");
    }
}