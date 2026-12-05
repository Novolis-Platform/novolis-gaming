namespace Novolis.Game.Procedural;

internal static class InfiniteChunkStreamUpdate
{
    public static void Sync(
        ChunkCoord center,
        int radius,
        HashSet<ChunkCoord> loaded,
        List<ChunkCoord> scratch,
        Action<ChunkCoord>? loadedCallback,
        Action<ChunkCoord>? unloadedCallback)
    {
        scratch.Clear();
        for (var dz = -radius; dz <= radius; dz++)
        for (var dx = -radius; dx <= radius; dx++)
            scratch.Add(new ChunkCoord(center.X + dx, center.Z + dz));

        foreach (var coord in scratch)
        {
            if (loaded.Add(coord))
                loadedCallback?.Invoke(coord);
        }

        UnloadOutside(center, radius, loaded, unloadedCallback);
    }

    static void UnloadOutside(
        ChunkCoord center,
        int radius,
        HashSet<ChunkCoord> loaded,
        Action<ChunkCoord>? unloadedCallback)
    {
        List<ChunkCoord>? toRemove = null;
        foreach (var coord in loaded)
        {
            if (IsInside(center, radius, coord))
                continue;
            toRemove ??= [];
            toRemove.Add(coord);
        }

        if (toRemove is null)
            return;

        foreach (var coord in toRemove)
        {
            loaded.Remove(coord);
            unloadedCallback?.Invoke(coord);
        }
    }

    static bool IsInside(ChunkCoord center, int radius, ChunkCoord coord) =>
        Math.Abs(coord.X - center.X) <= radius
        && Math.Abs(coord.Z - center.Z) <= radius;
}