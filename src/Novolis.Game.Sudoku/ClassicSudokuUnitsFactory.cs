namespace Novolis.Game.Sudoku;

internal static class ClassicSudokuUnitsFactory
{
    public static IReadOnlyList<SudokuUnit> Create() =>
        CreateRows()
            .Concat(CreateColumns())
            .Concat(CreateBoxes())
            .ToArray();

    static IEnumerable<SudokuUnit> CreateRows()
    {
        for (var row = 0; row < SudokuConstants.Size; row++)
        {
            yield return new SudokuUnit(
                $"row-{row + 1}",
                SudokuUnitKind.Row,
                Enumerable.Range(0, SudokuConstants.Size)
                    .Select(column => SudokuConstants.CellIndex(row, column)));
        }
    }

    static IEnumerable<SudokuUnit> CreateColumns()
    {
        for (var column = 0; column < SudokuConstants.Size; column++)
        {
            yield return new SudokuUnit(
                $"column-{column + 1}",
                SudokuUnitKind.Column,
                Enumerable.Range(0, SudokuConstants.Size)
                    .Select(row => SudokuConstants.CellIndex(row, column)));
        }
    }

    static IEnumerable<SudokuUnit> CreateBoxes()
    {
        for (var boxRow = 0; boxRow < SudokuConstants.BoxSize; boxRow++)
        for (var boxColumn = 0; boxColumn < SudokuConstants.BoxSize; boxColumn++)
        {
            yield return new SudokuUnit(
                $"box-{boxRow * SudokuConstants.BoxSize + boxColumn + 1}",
                SudokuUnitKind.Box,
                BuildBoxCells(boxRow, boxColumn));
        }
    }

    static IEnumerable<int> BuildBoxCells(int boxRow, int boxColumn)
    {
        for (var row = 0; row < SudokuConstants.BoxSize; row++)
        for (var column = 0; column < SudokuConstants.BoxSize; column++)
        {
            yield return SudokuConstants.CellIndex(
                boxRow * SudokuConstants.BoxSize + row,
                boxColumn * SudokuConstants.BoxSize + column);
        }
    }
}