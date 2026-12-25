using Players;

/// <summary>
/// Random rolls that must have the same result for every client of a match and for its replay.
/// Results depend only on the synchronized damage deck seeds and the given context, so nothing extra has to be sent or recorded.
/// </summary>
public static class SharedRandom
{
    /// <param name="context">Values that identify this roll, must be the same on all clients (round, subphase ID, etc.)</param>
    public static int Range(int minInclusive, int maxExclusive, params int[] context)
    {
        uint hash = Mix(2166136261, DamageDecks.GetDamageDeck(PlayerNo.Player1).Seed);
        hash = Mix(hash, DamageDecks.GetDamageDeck(PlayerNo.Player2).Seed);
        foreach (int value in context) hash = Mix(hash, value);

        return minInclusive + (int)(hash % (uint)(maxExclusive - minInclusive));
    }

    // MurmurHash3 finalizer
    private static uint Mix(uint hash, int value)
    {
        unchecked
        {
            hash = (hash ^ (uint)value) + 0x9E3779B9;
            hash = (hash ^ (hash >> 16)) * 0x85EBCA6B;
            hash = (hash ^ (hash >> 13)) * 0xC2B2AE35;
            return hash ^ (hash >> 16);
        }
    }
}
