using Novolis.Game.Procedural;

namespace Novolis.Game.Sudoku;

internal static class SudokuGeneratorCarving
{
    public static SudokuBoard Carve(
        SudokuBoard solution,
        ref SeededRng rng,
        SudokuDifficultyProfile profile,
        SudokuGenerationOptions options,
        SudokuSolver solver)
    {
        var puzzle = solution.Clone();
        var order = Enumerable.Range(0, SudokuConstants.CellCount).ToArray();
        SudokuGeneratorShuffle.Shuffle(order, ref rng);

        foreach (var cellIndex in order)
        {
            if (SudokuHelpers.CountFilled(puzzle) <= profile.MinimumClues)
                break;

            TryRemoveCells(puzzle, cellIndex, options, solver);
        }

        return puzzle;
    }

    static void TryRemoveCells(
        SudokuBoard puzzle,
        int cellIndex,
        SudokuGenerationOptions options,
        SudokuSolver solver)
    {
        var partner = SudokuConstants.CellCount - 1 - cellIndex;
        var cells = options.RotationalSymmetry && partner != cellIndex
            ? new[] { cellIndex, partner }
            : new[] { cellIndex };
        if (cells.Any(cell => puzzle.Get(cell) == SudokuConstants.Empty))
            return;

        var saved = cells.Select(puzzle.Get).ToArray();
        foreach (var cell in cells)
            puzzle.Clear(cell);

        if (!RemainsUnique(puzzle, solver))
        {
            for (var index = 0; index < cells.Length; index++)
                puzzle.Set(cells[index], saved[index]);
        }
    }

    static bool RemainsUnique(SudokuBoard puzzle, SudokuSolver solver)
    {
        var result = solver.Solve(
            puzzle,
            new SudokuSolveOptions
            {
                MaximumSolutions = 2,
                CaptureSteps = false,
            });
        return result.Status == SudokuSolveStatus.Solved && result.SolutionCount == 1;
    }
}