namespace Novolis.Game.Sudoku;

internal static class SudokuRuleSetValidation
{
    public static SudokuValidationResult Validate(
        SudokuBoard board,
        IReadOnlyList<SudokuUnit> units,
        IReadOnlyList<ISudokuConstraint> constraints)
    {
        ArgumentNullException.ThrowIfNull(board);
        var errors = new List<string>();
        AppendUnitErrors(board, units, errors);
        AppendConstraintErrors(board, constraints, errors);
        return errors.Count == 0
            ? SudokuValidationResult.Valid
            : new SudokuValidationResult(false, errors);
    }

    static void AppendUnitErrors(SudokuBoard board, IReadOnlyList<SudokuUnit> units, List<string> errors)
    {
        foreach (var unit in units)
        {
            var seen = new Dictionary<byte, int>();
            foreach (var cellIndex in unit.Cells)
                CheckUnitCell(board, unit, cellIndex, seen, errors);
        }
    }

    static void CheckUnitCell(
        SudokuBoard board,
        SudokuUnit unit,
        int cellIndex,
        Dictionary<byte, int> seen,
        List<string> errors)
    {
        var value = board.Get(cellIndex);
        if (value == SudokuConstants.Empty)
            return;

        if (seen.TryGetValue(value, out var previousCell))
        {
            errors.Add($"{unit.Id} repeats {value} at cells {previousCell} and {cellIndex}.");
            return;
        }

        seen[value] = cellIndex;
    }

    static void AppendConstraintErrors(
        SudokuBoard board,
        IReadOnlyList<ISudokuConstraint> constraints,
        List<string> errors)
    {
        foreach (var constraint in constraints)
        {
            for (var cellIndex = 0; cellIndex < SudokuConstants.CellCount; cellIndex++)
                CheckConstraintCell(board, constraint, cellIndex, errors);
        }
    }

    static void CheckConstraintCell(
        SudokuBoard board,
        ISudokuConstraint constraint,
        int cellIndex,
        List<string> errors)
    {
        var value = board.Get(cellIndex);
        if (value == SudokuConstants.Empty || constraint.Allows(board, cellIndex, value))
            return;

        errors.Add($"{constraint.Id} rejects value {value} at cell {cellIndex}.");
    }
}