namespace Novolis.Game.Procedural;

internal static class TrackSegmentFeatureFill
{
    public static void FillPlatformLoop(
        float segmentLength,
        float intensity,
        int lanes,
        SeededRng rng,
        List<TrackFeature> features)
    {
        var cursor = 2f;
        while (cursor < segmentLength - 2f)
        {
            if (TryAddGap(segmentLength, intensity, ref cursor, rng, features))
                continue;

            var platW = rng.NextSingle(4f, 10f);
            features.Add(new TrackFeature(TrackFeatureKind.Platform, cursor, platW, 1f, 0));
            cursor += platW;
            MaybeAddHazard(intensity, lanes, cursor, platW, rng, features);
            MaybeAddCollectible(lanes, cursor, platW, rng, features);
        }
    }

    public static void MaybeAddGate(
        float segmentLength,
        float intensity,
        int lanes,
        SeededRng rng,
        List<TrackFeature> features)
    {
        if (intensity <= 0.55f || rng.NextSingle() >= intensity)
            return;

        features.Add(new TrackFeature(
            TrackFeatureKind.Gate,
            segmentLength * 0.75f,
            2f,
            3f,
            rng.NextInt(0, lanes)));
    }

    static bool TryAddGap(
        float segmentLength,
        float intensity,
        ref float cursor,
        SeededRng rng,
        List<TrackFeature> features)
    {
        var gapChance = 0.12f + intensity * 0.35f;
        if (rng.NextSingle() >= gapChance || cursor <= 4f)
            return false;

        var gapW = rng.NextSingle(2.5f, 4.5f + intensity * 2f);
        features.Add(new TrackFeature(TrackFeatureKind.Gap, cursor, gapW, 0f, 0));
        cursor += gapW + rng.NextSingle(1f, 3f);
        return true;
    }

    static void MaybeAddHazard(
        float intensity,
        int lanes,
        float cursor,
        float platW,
        SeededRng rng,
        List<TrackFeature> features)
    {
        if (rng.NextSingle() >= 0.35f + intensity * 0.3f)
            return;

        var lane = rng.NextInt(0, lanes);
        features.Add(new TrackFeature(
            TrackFeatureKind.Hazard,
            cursor - platW * 0.5f,
            rng.NextSingle(1.2f, 2.4f),
            1.5f,
            lane));
    }

    static void MaybeAddCollectible(
        int lanes,
        float cursor,
        float platW,
        SeededRng rng,
        List<TrackFeature> features)
    {
        if (rng.NextSingle() >= 0.45f)
            return;

        features.Add(new TrackFeature(
            TrackFeatureKind.Collectible,
            cursor - platW * rng.NextSingle(0.2f, 0.8f),
            0.8f,
            1f,
            rng.NextInt(0, lanes)));
    }
}