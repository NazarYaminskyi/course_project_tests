namespace MangaCatalog.Web.Models;

public record Catalog(IReadOnlyList<WorkPage> Works, bool HasMangakas,
    string[] Genres, string? Q, string? Genre, string? Status, string? Sort)
{
    public static readonly Dictionary<string, string> Labels = new()
    {
        ["ongoing"] = "Виходить", ["completed"] = "Завершено",
        ["hiatus"] = "На паузі", ["cancelled"] = "Скасовано"
    };

    public static string FullName(Mangaka a) => $"{a.Name} {a.Surname}";
}

public record MangakaPage(Mangaka Mangaka, IReadOnlyList<Manga> Works);
public record WorkPage(Manga Work, Mangaka Mangaka);
public record MangakaSummary(Mangaka Mangaka, int WorkCount);
public record MangakaList(IReadOnlyList<MangakaSummary> Mangakas, string? Q);
