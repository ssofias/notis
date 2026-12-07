using System.Globalization;

namespace Notis.Shared.Tasks;

public static class TaskTitle
{
    public static bool TryNormalize(string? input, out string normalized)
    {
        normalized = "";

        if (input == null)
        {
            return false;
        }

        var trimmed = input.Trim();

        if (!HasVisibleCharacters(trimmed))
        {
            return false;
        }

        if (trimmed.Length > 200)
        {
            return false;
        }

        normalized = trimmed;

        return true;
    }

    private static bool HasVisibleCharacters(string text)
    {
        foreach (char c in text)
        {
            bool isWhiteSpace = char.IsWhiteSpace(c);
            bool isFormat = char.GetUnicodeCategory(c) == UnicodeCategory.Format;

            if (!isWhiteSpace && !isFormat)
            {
                return true;
            }
        }

        return false;
    }
}