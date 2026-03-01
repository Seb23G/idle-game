using System.Text;

/// <summary>
/// Static utility for formatting large numbers with suffixes (K, M, B, T, AA, AB...).
/// Uses StringBuilder to avoid GC allocations on the main thread.
/// </summary>
public static class NumberFormatter
{
    private static readonly string[] Suffixes = { "", "K", "M", "B", "T" };
    private static readonly StringBuilder sb = new StringBuilder(16);

    /// <summary>
    /// Format a number for display. Values below 1000 show as integers.
    /// Values 1K+ show with up to 2 decimal places and a suffix.
    /// Beyond T (trillions), uses two-letter notation: AA, AB, AC... AZ, BA, BB...
    /// </summary>
    public static string Format(double value)
    {
        if (value < 0) return "-" + Format(-value);
        if (value < 1000) return ((long)value).ToString();

        int magnitude = 0;
        double display = value;

        while (display >= 1000 && magnitude < int.MaxValue)
        {
            display /= 1000;
            magnitude++;
        }

        sb.Clear();

        if (magnitude < Suffixes.Length)
        {
            sb.AppendFormat("{0:0.##}", display);
            sb.Append(Suffixes[magnitude]);
        }
        else
        {
            // Beyond T: generate AA, AB, AC... AZ, BA, BB... notation
            int index = magnitude - Suffixes.Length;
            char first = (char)('A' + (index / 26));
            char second = (char)('A' + (index % 26));
            sb.AppendFormat("{0:0.##}", display);
            sb.Append(first);
            sb.Append(second);
        }

        return sb.ToString();
    }
}
