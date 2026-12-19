namespace AidAmena.BLL.Services;

internal static class TradeServiceMatcher
{
    private static readonly IReadOnlyDictionary<string, string[]> Terms = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
    {
        ["plumbing"] = ["plumb", "pipe", "water", "سباك", "سباكة", "مواسير"],
        ["electrical"] = ["electric", "wiring", "light", "كهرب", "كهرباء"],
        ["carpentry"] = ["carpent", "wood", "furniture", "نجار", "نجارة", "خشب"],
        ["ac & cooling"] = ["air condition", "cool", "hvac", "تكييف", "تبريد"],
        ["painting & decor"] = ["paint", "decor", "دهان", "نقاشة", "ديكور"],
        ["home cleaning"] = ["clean", "housekeep", "تنظيف", "نظافة"]
    };

    public static bool Matches(string? profession, string? serviceName, string? categoryName)
    {
        if (string.IsNullOrWhiteSpace(profession)) return false;
        var professionKey = Terms.Keys.FirstOrDefault(key => profession.Contains(key, StringComparison.OrdinalIgnoreCase));
        if (professionKey is null) return false;
        return Terms[professionKey].Any(term => Contains(serviceName, term) || Contains(categoryName, term));
    }

    private static bool Contains(string? value, string term) =>
        !string.IsNullOrWhiteSpace(value) && value.Contains(term, StringComparison.OrdinalIgnoreCase);
}
