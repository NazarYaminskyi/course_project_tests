using MangaCatalog.Web.Data;
using MangaCatalog.Web.Models;

namespace MangaCatalog.Web.Services;

public sealed class MangakaService(IMangakaRepository repository)
{
    public MangakaList Search(string? q = null) =>
        new(repository.SearchMangakas(q?.Trim().ToLowerInvariant()), q);

    public IReadOnlyList<Mangaka> GetAll() => repository.GetMangakas();

    public Mangaka GetById(long id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return repository.FindMangaka(id)
            ?? throw new KeyNotFoundException($"Манґаку з ID {id} не знайдено.");
    }

    public IReadOnlyList<Manga> GetAllMangasByMangaka(long id)
    {
        var mangaka = GetById(id);
        return repository.GetWorks(mangaka.Id);
    }

    public Mangaka Create(MangakaRequest request)
    {
        var mangaka = BuildMangaka(0, request);
        return repository.Add(mangaka);
    }

    public Mangaka Update(long id, MangakaRequest request)
    {
        var original = GetById(id);
        var updated = BuildMangaka(original.Id, request);
        repository.Update(updated);
        return updated;
    }

    public void DeleteById(long id)
    {
        if (GetAllMangasByMangaka(id).Count > 0)
            throw new InvalidOperationException("Неможливо видалити манґаку, який має твори.");

        repository.DeleteMangaka(id);
    }

    public void DeleteAll()
    {
        if (repository.HasAnyWorks())
            throw new InvalidOperationException("У каталозі залишилися твори. Манґак не видалено.");

        repository.DeleteAllMangakas();
    }

    private static Mangaka BuildMangaka(long id, MangakaRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return new Mangaka(request.BirthYear, request.DebutYear)
        {
            Id = id,
            Name = request.Name,
            Surname = request.Surname
        };
    }
}
