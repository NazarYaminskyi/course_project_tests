using MangaCatalog.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MangaCatalog.Web.Data;

public sealed class MangaRepository(CatalogDbContext db) : IMangaRepository
{
    public IReadOnlyList<WorkPage> SearchWorks(string? term, string? genre, string? status, MangaOrder order) =>
        CatalogQueries.Works(db.Mangas.AsNoTracking(), db.Mangakas.AsNoTracking(),
            term, genre, status, order).ToList();

    public string[] GetGenres() => CatalogQueries.Genres(db.Mangas).ToArray();
    public bool HasMangakas() => db.Mangakas.Any();
    public bool MangakaExists(long id) => db.Mangakas.Any(a => a.Id == id);
    public int CountByMangaka(long id) => db.Mangas.Count(m => m.MangakaId == id);
    public IReadOnlyList<Manga> GetMangas() => db.Mangas.AsNoTracking().OrderBy(m => m.Id).ToList();
    public Manga? FindManga(long id) => db.Mangas.AsNoTracking().SingleOrDefault(m => m.Id == id);
    public Manga Add(Manga manga) => db.Save(manga, EntityState.Added);
    public void Update(Manga manga) => db.Save(manga, EntityState.Modified);
    public void DeleteManga(long id) => db.Mangas.Where(m => m.Id == id).ExecuteDelete();
    public void DeleteAllMangas() => db.Mangas.ExecuteDelete();
}
