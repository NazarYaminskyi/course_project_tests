namespace MangaCatalog.Web.Models;

internal static class CatalogRules
{
    public static string RequiredText(string value, string property)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, property);
        return value.Trim();
    }

    public static int Year(int value, string property)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, 1700, property);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, DateTime.UtcNow.Year, property);
        return value;
    }
}
