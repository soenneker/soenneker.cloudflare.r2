using System;
using System.Buffers;

namespace Soenneker.Cloudflare.R2;

internal static class R2ObjectKey
{
    private static readonly SearchValues<char> _unescaped = SearchValues.Create("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._~/");

    internal static string Escape(string key)
    {
        if (!key.AsSpan().ContainsAnyExcept(_unescaped))
            return key;

        // Keep separators literal without creating a second string for the replacement.
        Span<char> buffer = stackalloc char[512];
        int written = 0;
        foreach (Range range in key.AsSpan().Split('/'))
        {
            if (!Uri.TryEscapeDataString(key.AsSpan(range), buffer[written..], out int count))
                return Uri.EscapeDataString(key).Replace("%2F", "/", StringComparison.Ordinal);

            written += count;
            if (range.End.Value < key.Length)
            {
                if (written == buffer.Length)
                    return Uri.EscapeDataString(key).Replace("%2F", "/", StringComparison.Ordinal);
                buffer[written++] = '/';
            }
        }

        return new string(buffer[..written]);
    }
}
