// Display counts for regular English nouns. Leave mass nouns such as infantry unchanged.
internal static class PlayerCount
{
    internal static string Of(long count, string singular) =>
        count.ToString("N0", System.Globalization.CultureInfo.InvariantCulture) + " " + singular + (count == 1 ? "" : "s");

    internal static string Days(long count) => Of(count, "day");
}
