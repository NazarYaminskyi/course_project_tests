using MangaCatalog.Web.Models;
using MangaCatalog.Web.Data;

namespace MangaCatalog.UnitTests;

internal sealed class FakeRepository : IMangaRepository, IMangakaRepository
{
    public List<Manga> Saved { get; } = [];
    public List<Mangaka> Mangakas { get; } = [];
    public int? WorkCount { get; set; }

    public FakeRepository()
    {
        Add(new Mangaka(1980, 2000) { Id = 7, Name = "Акі", Surname = "Морі" });
    }

    public bool MangakaExists(long id) => FindMangaka(id) != null;
    public int CountByMangaka(long id) => id == 7 && WorkCount.HasValue ? WorkCount.Value : GetWorks(id).Count;
    public IReadOnlyList<Manga> GetMangas() => Saved.ToArray();
    public Manga? FindManga(long id) => Saved.SingleOrDefault(m => m.Id == id);
    private long lastMangaId;
    private long lastMangakaId;

    public Manga Add(Manga manga)
    {
        if (manga.Id == 0)
            manga = new Manga
            {
                Id = ++lastMangaId, MangakaId = manga.MangakaId,
                Title = manga.Title, Genre = manga.Genre, Status = manga.Status,
                VolumesCount = manga.VolumesCount, ReleaseYear = manga.ReleaseYear
            };

        lastMangaId = Math.Max(lastMangaId, manga.Id);
        Saved.Add(manga);
        return manga;
    }

    public void Update(Manga manga) => Saved[Saved.FindIndex(m => m.Id == manga.Id)] = manga;
    public void DeleteManga(long id) => Saved.RemoveAll(m => m.Id == id);
    public void DeleteAllMangas() => Saved.Clear();

    public IReadOnlyList<WorkPage> SearchWorks(string? term, string? genre, string? status, MangaOrder order) =>
        CatalogQueries.Works(Saved.AsQueryable(), Mangakas.AsQueryable(), term, genre, status, order).ToList();

    public string[] GetGenres() => CatalogQueries.Genres(Saved.AsQueryable()).ToArray();
    public bool HasMangakas() => Mangakas.Count > 0;
    public IReadOnlyList<MangakaSummary> SearchMangakas(string? term) =>
        CatalogQueries.Summaries(Mangakas.AsQueryable(), Saved.AsQueryable(), term).ToList();

    public IReadOnlyList<Mangaka> GetMangakas() => CatalogQueries.Mangakas(Mangakas.AsQueryable()).ToList();
    public Mangaka? FindMangaka(long id) => Mangakas.SingleOrDefault(a => a.Id == id);
    public IReadOnlyList<Manga> GetWorks(long mangakaId) => Saved.Where(m => m.MangakaId == mangakaId).ToArray();
    public bool HasAnyWorks() => Saved.Count > 0;
    public Mangaka Add(Mangaka mangaka)
    {
        if (mangaka.Id == 0)
            mangaka = new Mangaka(mangaka.BirthYear, mangaka.DebutYear)
            {
                Id = ++lastMangakaId, Name = mangaka.Name, Surname = mangaka.Surname
            };

        lastMangakaId = Math.Max(lastMangakaId, mangaka.Id);
        Mangakas.Add(mangaka);
        return mangaka;
    }

    public void Update(Mangaka mangaka) => Mangakas[Mangakas.FindIndex(a => a.Id == mangaka.Id)] = mangaka;
    public void DeleteMangaka(long id) => Mangakas.RemoveAll(a => a.Id == id);
    public void DeleteAllMangakas() => Mangakas.Clear();

    public Manga SeedWork(long id, long mangakaId = 7)
    {
        var manga = new Manga
        {
            Id = id, MangakaId = mangakaId, Title = "Ліс", Genre = "Драма",
            Status = "ongoing", VolumesCount = 2, ReleaseYear = 2008
        };
        Add(manga);
        return manga;
    }
}
