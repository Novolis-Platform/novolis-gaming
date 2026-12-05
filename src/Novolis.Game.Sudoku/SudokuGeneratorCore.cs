using Novolis.Game.Procedural;

namespace Novolis.Game.Sudoku;

internal sealed class SudokuGeneratorCore
{
    public SudokuGeneratorCore(SudokuRuleSet ruleset)
    {
        Ruleset = ruleset;
        Solver = new SudokuSolver(ruleset);
    }

    public SudokuRuleSet Ruleset { get; }
    public SudokuSolver Solver { get; }

    public SudokuBoard GenerateCompleteGrid(ref SeededRng rng)
    {
        var board = new SudokuBoard();
        if (!Fill(board, ref rng))
            throw new InvalidOperationException("The Sudoku ruleset could not produce a complete grid.");
        return board;
    }

    bool Fill(SudokuBoard board, ref SeededRng rng)
    {
        var (cellIndex, candidates) = FindMinimumRemainingValue(board);
        if (cellIndex < 0)
            return board.IsSolved(Ruleset);
        if (candidates.IsEmpty)
            return false;

        var values = candidates.Values().ToArray();
        SudokuGeneratorShuffle.Shuffle(values, ref rng);
        foreach (var value in values)
        {
            board.Set(cellIndex, value);
            if (Fill(board, ref rng))
                return true;
            board.Clear(cellIndex);
        }

        return false;
    }

    (int CellIndex, CandidateMask Candidates) FindMinimumRemainingValue(SudokuBoard board)
    {
        var selectedCell = -1;
        var selectedCandidates = CandidateMask.None;
        var smallestCount = int.MaxValue;
        for (var cellIndex = 0; cellIndex < SudokuConstants.CellCount; cellIndex++)
        {
            if (board.Get(cellIndex) != SudokuConstants.Empty)
                continue;
            var candidates = Solver.GetCandidates(board, cellIndex);
            if (candidates.Count < smallestCount)
            {
                selectedCell = cellIndex;
                selectedCandidates = candidates;
                smallestCount = candidates.Count;
                if (smallestCount <= 1)
                    break;
            }
        }

        return (selectedCell, selectedCandidates);
    }
}