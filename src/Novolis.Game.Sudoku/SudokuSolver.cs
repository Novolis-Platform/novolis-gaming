namespace Novolis.Game.Sudoku;

/// <summary>
/// Classic-capable Sudoku solver. It first applies deterministic singles and
/// then uses minimum-remaining-values backtracking when allowed.
/// </summary>
public sealed class SudokuSolver
{
    readonly SudokuSolverSearchEngine _searchEngine;

    /// <summary>Creates a solver for a ruleset.</summary>
    public SudokuSolver(SudokuRuleSet? ruleset = null)
    {
        Ruleset = ruleset ?? ClassicSudokuRuleSet.Default;
        _searchEngine = new SudokuSolverSearchEngine(this);
    }

    /// <summary>Rules used for candidates, validation, and search.</summary>
    public SudokuRuleSet Ruleset { get; }

    /// <summary>Solves a board or reports why it cannot be solved.</summary>
    public SudokuSolveResult Solve(
        SudokuBoard board,
        SudokuSolveOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(board);
        options ??= new SudokuSolveOptions();
        var maximumSolutions = System.Math.Max(1, options.MaximumSolutions);
        var validation = Ruleset.Validate(board);
        if (!validation.IsValid)
        {
            return new SudokuSolveResult
            {
                Status = SudokuSolveStatus.Invalid,
                Statistics = new SudokuSolveStatistics(),
            };
        }

        var state = new SearchState(maximumSolutions, options.CaptureSteps);
        var working = board.Clone();
        var path = new List<SudokuSolveStep>();
        if (!_searchEngine.Propagate(working, state, path))
        {
            return state.CreateResult(
                SudokuSolveStatus.Unsolvable,
                solution: null,
                solutionCount: 0,
                steps: path);
        }

        if (working.IsComplete)
        {
            return state.CreateResult(
                SudokuSolveStatus.Solved,
                working,
                solutionCount: 1,
                steps: path);
        }

        if (options.LogicOnly)
        {
            return state.CreateResult(
                SudokuSolveStatus.Stalled,
                working,
                solutionCount: 0,
                steps: path);
        }

        _searchEngine.Search(state, working, depth: 0, path);
        var status = state.Solutions.Count switch
        {
            0 => SudokuSolveStatus.Unsolvable,
            1 => SudokuSolveStatus.Solved,
            _ => SudokuSolveStatus.MultipleSolutions,
        };
        return state.CreateResult(
            status,
            state.Solutions.FirstOrDefault(),
            state.Solutions.Count,
            state.FirstSolutionSteps is { } firstSteps ? firstSteps : path);
    }

    /// <summary>Returns legal candidates for an empty cell.</summary>
    public CandidateMask GetCandidates(SudokuBoard board, int cellIndex)
    {
        ArgumentNullException.ThrowIfNull(board);
        SudokuConstants.ValidateCellIndex(cellIndex);
        if (board.Get(cellIndex) != SudokuConstants.Empty)
            return CandidateMask.None;

        var candidates = CandidateMask.All;
        foreach (var peer in Ruleset.GetPeers(cellIndex))
        {
            var value = board.Get(peer);
            if (value != SudokuConstants.Empty)
                candidates = candidates.Remove(value);
        }

        for (byte value = 1; value <= SudokuConstants.SymbolCount; value++)
        {
            if (candidates.Contains(value)
                && Ruleset.Constraints.Any(constraint =>
                    !constraint.Allows(board, cellIndex, value)))
            {
                candidates = candidates.Remove(value);
            }
        }

        return candidates;
    }

    /// <summary>Returns candidates for every cell in row-major order.</summary>
    public CandidateMask[] GetCandidateGrid(SudokuBoard board)
    {
        ArgumentNullException.ThrowIfNull(board);
        var candidates = new CandidateMask[SudokuConstants.CellCount];
        for (var cellIndex = 0; cellIndex < candidates.Length; cellIndex++)
            candidates[cellIndex] = GetCandidates(board, cellIndex);
        return candidates;
    }

    internal sealed class SearchState(int maximumSolutions, bool captureSteps)
    {
        public int MaximumSolutions { get; } = maximumSolutions;
        public bool CaptureSteps { get; } = captureSteps;
        public List<SudokuBoard> Solutions { get; } = [];
        public SudokuSolveStep[]? FirstSolutionSteps { get; set; }
        public int LogicalSteps { get; set; }
        public int SearchNodes { get; set; }
        public int Backtracks { get; set; }
        public int MaxSearchDepth { get; set; }

        public SudokuSolveResult CreateResult(
            SudokuSolveStatus status,
            SudokuBoard? solution,
            int solutionCount,
            IReadOnlyList<SudokuSolveStep> steps) =>
            new()
            {
                Status = status,
                Solution = solution,
                SolutionCount = solutionCount,
                Statistics = new SudokuSolveStatistics
                {
                    LogicalSteps = LogicalSteps,
                    SearchNodes = SearchNodes,
                    Backtracks = Backtracks,
                    MaxSearchDepth = MaxSearchDepth,
                },
                Steps = steps,
            };
    }
}
