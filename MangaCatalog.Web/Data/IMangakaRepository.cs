using MangaCatalog.Web.Models;

namespace MangaCatalog.Web.Data;

public interface IMangakaRepository
{
    IReadOnlyList<MangakaSummary> SearchMangakas(string? term);
    IReadOnlyList<Mangaka> GetMangakas();
    Mangaka? FindMangaka(long id);
    IReadOnlyList<Manga> GetWorks(long mangakaId);
    bool HasAnyWorks();
    Mangaka Add(Mangaka mangaka);
    void Update(Mangaka mangaka);
    void DeleteMangaka(long id);
    void DeleteAllMangakas();
}
