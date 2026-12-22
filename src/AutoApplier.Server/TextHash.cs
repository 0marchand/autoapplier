namespace AutoApplier.Server;

public static class TextHash
{
    // 32-bit FNV-1a, but over whole UTF-16 code units, not bytes as in the standard: simpler,
    // and only hash() in helper.js has to match. Change both together, or every posting is a
    // mismatch.
    public static string Compute(string text)
    {
        var hash = 0x811c9dc5;
        foreach (var codeUnit in text)
            hash = unchecked((hash ^ codeUnit) * 0x01000193);
        return hash.ToString("x8");
    }
}
