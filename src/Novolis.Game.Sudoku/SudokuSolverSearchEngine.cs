namespace Novolis.Game.Sudoku;

internal sealed class SudokuSolverSearchEngine
{
    readonly SudokuSolver _solver;

    public SudokuSolverSearchEngine(SudokuSolver solver) => _solver = solver;

    public void Search(
        SudokuSolver.SearchState state,
        SudokuBoard board,
        int depth,
        List<SudokuSolveStep> path)
    {
        if (state.Solutions.Count >= state.MaximumSolutions)
            return;

        if (!Propagate(board, state, path))
        {
            state.Backtracks++;
            return;
        }

        if (board.IsComplete)
        {
            RecordSolution(state, board, path);
            return;
        }

        var (cellIndex, candidates) = FindMinimumRemainingValue(board);
        if (cellIndex < 0 || candidates.IsEmpty)
        {
            state.Backtracks++;
            return;
        }

        TryCandidateBranches(state, board, depth, path, cellIndex, candidates);
    }

    public bool Propagate(SudokuBoard board, SudokuSolver.SearchState state, List<SudokuSolveStep> path)
    {
        while (true)
        {
            switch (ApplyNakedSingles(board, state, path))
            {
                case SudokuPropagationStep.Failed:
                    return false;
                case SudokuPropagationStep.Applied:
                    continue;
            }

            switch (ApplyHiddenSingles(board, state, path))
            {
                case SudokuPropagationStep.Failed:
                    return false;
                case SudokuPropagationStep.Applied:
                    continue;
                case SudokuPropagationStep.Unchanged:
                    return true;
            }
        }
    }

    enum SudokuPropagationStep
    {
        Unchanged = 0,
        Applied = 1,
        Failed = -1,
    }

    void RecordSolution(SudokuSolver.SearchState state, SudokuBoard board, List<SudokuSolveStep> path)
    {
        state.Solutions.Add(board.Clone());
        if (state.FirstSolutionSteps is null)
            state.FirstSolutionSteps = path.ToArray();
    }

    void TryCandidateBranches(
        SudokuSolver.SearchState state,
        SudokuBoard board,
        int depth,
        List<SudokuSolveStep> path,
        int cellIndex,
        CandidateMask candidates)
    {
        foreach (var value in candidates.Values())
        {
            if (TryBranchValue(state, board, depth, path, cellIndex, value))
                return;
        }
    }

    bool TryBranchValue(
        SudokuSolver.SearchState state,
        SudokuBoard board,
        int depth,
        List<SudokuSolveStep> path,
        int cellIndex,
        byte value)
    {
        if (state.Solutions.Count >= state.MaximumSolutions)
            return true;

        RunBranchSearch(state, board, depth, path, cellIndex, value);
        return false;
    }

    void RunBranchSearch(
        SudokuSolver.SearchState state,
        SudokuBoard board,
        int depth,
        List<SudokuSolveStep> path,
        int cellIndex,
        byte value)
    {
        state.SearchNodes++;
        state.MaxSearchDepth = System.Math.Max(state.MaxSearchDepth, depth + 1);
        var branch = board.Clone();
        branch.Set(cellIndex, value);
        var branchPath = BuildBranchPath(state, path, cellIndex, value);

        var solutionCountBefore = state.Solutions.Count;
        Search(state, branch, depth + 1, branchPath);
        if (state.Solutions.Count == solutionCountBefore)
            state.Backtracks++;
    }

    static List<SudokuSolveStep> BuildBranchPath(
        SudokuSolver.SearchState state,
        List<SudokuSolveStep> path,
        int cellIndex,
        byte value)
    {
        var branchPath = new List<SudokuSolveStep>(path);
        if (state.CaptureSteps)
        {
            branchPath.Add(new SudokuSolveStep(
                cellIndex,
                value,
                SudokuTechnique.Guess,
                $"Tried {value} at cell {cellIndex} using minimum remaining values."));
        }

        return branchPath;
    }

    SudokuPropagationStep ApplyNakedSingles(
        SudokuBoard board,
        SudokuSolver.SearchState state,
        List<SudokuSolveStep> path)
    {
        for (var cellIndex = 0; cellIndex < SudokuConstants.CellCount; cellIndex++)
        {
            if (board.Get(cellIndex) != SudokuConstants.Empty)
                continue;

            var candidates = _solver.GetCandidates(board, cellIndex);
            if (candidates.IsEmpty)
                return SudokuPropagationStep.Failed;
            if (!candidates.IsSingle)
                continue;

            Place(
                board,
                state,
                path,
                cellIndex,
                candidates.SingleValue,
                SudokuTechnique.NakedSingle,
                $"Only candidate for cell {cellIndex}.");
            return SudokuPropagationStep.Applied;
        }

        return SudokuPropagationStep.Unchanged;
    }

    SudokuPropagationStep ApplyHiddenSingles(
        SudokuBoard board,
        SudokuSolver.SearchState state,
        List<SudokuSolveStep> path)
    {
        foreach (var unit in _solver.Ruleset.Units)
        {
            var step = TryHiddenSingleInUnit(board, state, path, unit);
            if (step != SudokuPropagationStep.Unchanged)
                return step;
        }

        return SudokuPropagationStep.Unchanged;
    }

    SudokuPropagationStep TryHiddenSingleInUnit(
        SudokuBoard board,
        SudokuSolver.SearchState state,
        List<SudokuSolveStep> path,
        SudokuUnit unit)
    {
        for (byte value = 1; value <= SudokuConstants.SymbolCount; value++)
        {
            if (unit.Cells.Any(cell => board.Get(cell) == value))
                continue;

            var possibleCells = unit.Cells
                .Where(cell => board.Get(cell) == SudokuConstants.Empty)
                .Where(cell => _solver.GetCandidates(board, cell).Contains(value))
                .ToArray();
            if (possibleCells.Length == 0)
                return SudokuPropagationStep.Failed;

            if (possibleCells.Length != 1)
                continue;

            Place(
                board,
                state,
                path,
                possibleCells[0],
                value,
                SudokuTechnique.HiddenSingle,
                $"{value} appears only once as a candidate in {unit.Id}.");
            return SudokuPropagationStep.Applied;
        }

        return SudokuPropagationStep.Unchanged;
    }

    static void Place(
        SudokuBoard board,
        SudokuSolver.SearchState state,
        List<SudokuSolveStep> path,
        int cellIndex,
        byte value,
        SudokuTechnique technique,
        string reason)
    {
        board.Set(cellIndex, value);
        state.LogicalSteps++;
        if (state.CaptureSteps)
        {
            path.Add(new SudokuSolveStep(
                cellIndex,
                value,
                technique,
                reason));
        }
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

            var candidates = _solver.GetCandidates(board, cellIndex);
            if (candidates.Count < smallestCount)
            {
                selectedCell = cellIndex;
                selectedCandidates = candidates;
                smallestCount = candidates.Count;
                if (smallestCount <= 2)
                    break;
            }
        }

        return (selectedCell, selectedCandidates);
    }
}