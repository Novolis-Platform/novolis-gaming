using Novolis.Game.Procedural;

namespace Novolis.Game.Sudoku;

internal static class SudokuGeneratorShuffle
{
    public static void Shuffle<T>(T[] values, ref SeededRng rng)
    {
        for (var index = values.Length - 1; index > 0; index--)
        {
            var other = rng.NextInt(0, index + 1);
            (values[index], values[other]) = (values[other], values[index]);
        }
    }
}