using MangaCatalog.Web.Data;
using MangaCatalog.Web.Models;

namespace MangaCatalog.Web.Services;

public sealed class MangaService(IMangaRepository repository)
{
    private const int MaxWorksPerMangaka = 150;

    public Catalog Search(string? q = null, string? genre = null, string? status = null, string? sort = null)
    {
        var order = sort switch
        {
            "old" => MangaOrder.Oldest,
            "title" => MangaOrder.Title,
            _ => MangaOrder.Newest
        };
        var rows = repository.SearchWorks(q?.Trim().ToLowerInvariant(), genre, status, order);
        var genres = repository.GetGenres();
        var hasMangakas = genres.Length > 0 || repository.HasMangakas();
        return new Catalog(rows, hasMangakas, genres, q, genre, status, sort);
    }

    public IReadOnlyList<Manga> GetAll() => repository.GetMangas();

    public Manga GetById(long id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return repository.FindManga(id)
            ?? throw new KeyNotFoundException($"Манґу з ID {id} не знайдено.");
    }

    public Manga Create(MangaRequest request)
    {
        var manga = BuildManga(0, request);
        EnsureMangakaCanAcceptWork(manga.MangakaId);
        return repository.Add(manga);
    }

    public Manga Update(long id, MangaRequest request)
    {
        var original = GetById(id);
        var updated = BuildManga(id, request);

        // Редагування без зміни манґаки не збільшує кількість його творів.
        if (original.MangakaId != updated.MangakaId)
            EnsureMangakaCanAcceptWork(updated.MangakaId);

        repository.Update(updated);
        return updated;
    }

    public void DeleteById(long id)
    {
        var manga = GetById(id);
        repository.DeleteManga(manga.Id);
    }

    public void DeleteAll() => repository.DeleteAllMangas();

    private static Manga BuildManga(long id, MangaRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return new Manga
        {
            Id = id,
            MangakaId = request.MangakaId,
            Title = request.Title,
            Genre = request.Genre,
            VolumesCount = request.VolumesCount,
            Status = request.Status,
            ReleaseYear = request.ReleaseYear
        };
    }

    private void EnsureMangakaCanAcceptWork(long mangakaId)
    {
        if (!repository.MangakaExists(mangakaId))
            throw new KeyNotFoundException("Манґаку не знайдено.");

        if (repository.CountByMangaka(mangakaId) >= MaxWorksPerMangaka)
            throw new InvalidOperationException($"Манґака вже має {MaxWorksPerMangaka} творів.");
    }
}
