using MangaCatalog.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MangaCatalog.Web.Data;

public sealed class MangakaRepository(CatalogDbContext db) : IMangakaRepository
{
    public IReadOnlyList<MangakaSummary> SearchMangakas(string? term) =>
        CatalogQueries.Summaries(db.Mangakas.AsNoTracking(), db.Mangas, term).ToList();

    public IReadOnlyList<Mangaka> GetMangakas() => CatalogQueries.Mangakas(db.Mangakas.AsNoTracking()).ToList();
    public Mangaka? FindMangaka(long id) => db.Mangakas.AsNoTracking().SingleOrDefault(a => a.Id == id);
    public IReadOnlyList<Manga> GetWorks(long mangakaId) => db.Mangas.AsNoTracking()
        .Where(m => m.MangakaId == mangakaId).OrderBy(m => m.Id).ToList();
    public bool HasAnyWorks() => db.Mangas.Any();
    public Mangaka Add(Mangaka mangaka) => db.Save(mangaka, EntityState.Added);
    public void Update(Mangaka mangaka) => db.Save(mangaka, EntityState.Modified);
    public void DeleteMangaka(long id) => db.Mangakas.Where(a => a.Id == id).ExecuteDelete();
    public void DeleteAllMangakas() => db.Mangakas.ExecuteDelete();
}
