namespace Novolis.Game.Procedural;

/// <summary>
/// Deterministic infinite-runner track generator. Call <see cref="Segment"/> for any index —
/// segments are independent given the world seed (real-time streaming friendly).
/// </summary>
public sealed class InfiniteTrackGenerator
{
    readonly ulong _seed;
    readonly float _segmentLength;
    readonly int _lanes;
    readonly DifficultyRamp _difficulty;

    /// <param name="seed">World seed.</param>
    /// <param name="segmentLength">Length of each segment along +X.</param>
    /// <param name="lanes">Lane count for features (0..lanes-1).</param>
    /// <param name="difficulty">Optional distance → intensity curve.</param>
    public InfiniteTrackGenerator(
        ulong seed,
        float segmentLength = 40f,
        int lanes = 3,
        DifficultyRamp? difficulty = null)
    {
        _seed = seed == 0 ? 1UL : seed;
        _segmentLength = Math.Max(4f, segmentLength);
        _lanes = Math.Clamp(lanes, 1, 8);
        _difficulty = difficulty ?? DifficultyRamp.Default;
    }

    /// <summary>Segment length along +X.</summary>
    public float SegmentLength => _segmentLength;

    /// <summary>Maps world X to segment index.</summary>
    public int IndexAt(float worldX) =>
        (int)MathF.Floor(worldX / _segmentLength);

    /// <summary>Builds (or rebuilds) the segment at <paramref name="index"/>.</summary>
    public TrackSegment Segment(int index)
    {
        var start = index * _segmentLength;
        var intensity = _difficulty.Evaluate(start);
        var rng = new SeededRng(SeededRng.Mix(_seed, index, 17));
        var features = new List<TrackFeature>(8);
        TrackSegmentFeatureFill.FillPlatformLoop(_segmentLength, intensity, _lanes, rng, features);
        TrackSegmentFeatureFill.MaybeAddGate(_segmentLength, intensity, _lanes, rng, features);
        return new TrackSegment(index, start, _segmentLength, features);
    }
}
