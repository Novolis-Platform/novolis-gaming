namespace Novolis.Game.Sudoku;

/// <summary>Classic Sudoku topology: nine rows, nine columns, and nine boxes.</summary>
public sealed class ClassicSudokuRuleSet : SudokuRuleSet
{
    private ClassicSudokuRuleSet()
        : base("classic", ClassicSudokuUnitsFactory.Create())
    {
    }

    /// <summary>Shared immutable classic ruleset.</summary>
    public static SudokuRuleSet Default { get; } = new ClassicSudokuRuleSet();

}
