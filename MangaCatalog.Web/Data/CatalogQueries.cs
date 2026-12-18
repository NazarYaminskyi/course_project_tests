using MangaCatalog.Web.Models;

namespace MangaCatalog.Web.Data;

public enum MangaOrder { Newest, Oldest, Title }

public static class CatalogQueries
{
    public static IQueryable<WorkPage> Works(IQueryable<Manga> works, IQueryable<Mangaka> mangakas,
        string? term, string? genre, string? status, MangaOrder order)
    {
        var rows = from work in works
                   join mangaka in mangakas on work.MangakaId equals mangaka.Id
                   select new { work, mangaka };

        if (!string.IsNullOrEmpty(term))
            rows = rows.Where(x => x.work.Title.ToLower().Contains(term)
                || (x.mangaka.Name + " " + x.mangaka.Surname).ToLower().Contains(term));
        if (!string.IsNullOrEmpty(genre))
            rows = rows.Where(x => x.work.Genre == genre);
        if (!string.IsNullOrEmpty(status))
            rows = rows.Where(x => x.work.Status == status);

        var sorted = order switch
        {
            MangaOrder.Oldest => rows.OrderBy(x => x.work.ReleaseYear),
            MangaOrder.Title => rows.OrderBy(x => x.work.Title),
            _ => rows.OrderByDescending(x => x.work.ReleaseYear)
        };
        return sorted.ThenByDescending(x => x.work.Id)
            .Select(x => new WorkPage(x.work, x.mangaka));
    }

    public static IOrderedQueryable<Mangaka> Mangakas(IQueryable<Mangaka> mangakas, string? term = null)
    {
        if (!string.IsNullOrEmpty(term))
            mangakas = mangakas.Where(a => (a.Name + " " + a.Surname).ToLower().Contains(term));

        return mangakas.OrderBy(a => a.Surname).ThenBy(a => a.Id);
    }

    public static IQueryable<MangakaSummary> Summaries(IQueryable<Mangaka> mangakas,
        IQueryable<Manga> works, string? term) =>
        Mangakas(mangakas, term).Select(a => new MangakaSummary(a, works.Count(m => m.MangakaId == a.Id)));

    public static IQueryable<string> Genres(IQueryable<Manga> works) =>
        works.Select(m => m.Genre).Distinct().OrderBy(g => g);
}
