using MangaCatalog.Web.Models;

namespace MangaCatalog.Web.Data;

public interface IMangaRepository
{
    IReadOnlyList<WorkPage> SearchWorks(string? term, string? genre, string? status, MangaOrder order);
    string[] GetGenres();
    bool HasMangakas();
    bool MangakaExists(long id);
    int CountByMangaka(long id);
    IReadOnlyList<Manga> GetMangas();
    Manga? FindManga(long id);
    Manga Add(Manga manga);
    void Update(Manga manga);
    void DeleteManga(long id);
    void DeleteAllMangas();
}
