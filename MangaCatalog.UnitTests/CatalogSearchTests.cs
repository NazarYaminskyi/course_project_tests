using MangaCatalog.Web.Models;
using MangaCatalog.Web.Services;

namespace MangaCatalog.UnitTests;

public class CatalogSearchTests
{
    private readonly MangaService manga;
    private readonly MangakaService mangakas;

    public CatalogSearchTests()
    {
        var repo = new FakeRepository();
        manga = new MangaService(repo);
        mangakas = new MangakaService(repo);
        var second = mangakas.Create(new("Юкі", "Араї", 1980, 2000));
        mangakas.Create(new("Кай", "Яно", 1970, 1991));
        manga.Create(new(7, "Зима", "Драма", 3, "ongoing", 2020));
        manga.Create(new(7, "Весна", "Драма", 1, "completed", 2010));
        manga.Create(new(second.Id, "Атлас 100%", "Фентезі", 2, "ongoing", 2020));
    }

    [Theory]
    [InlineData("  ЗИМ  ", null, null, "Зима")]
    [InlineData("акі морі", "Драма", "completed", "Весна")]
    [InlineData("АРАЇ", null, "ongoing", "Атлас 100%")]
    [InlineData("%", null, null, "Атлас 100%")]
    public void Search_TitleOrMangakaWithFilters_ReturnsMatchingWorkAndAllGenres(string q, string? genre, string? status, string title)
    {
        var result = manga.Search(q, genre, status);
        var row = Assert.Single(result.Works);
        Assert.Equal(title, row.Work.Title);
        Assert.Equal(row.Mangaka.Id, row.Work.MangakaId);
        Assert.Equal(new[] { "Драма", "Фентезі" }, result.Genres);
    }

    [Theory]
    [InlineData(null, "Атлас 100%|Зима|Весна")]
    [InlineData("unknown", "Атлас 100%|Зима|Весна")]
    [InlineData("new", "Атлас 100%|Зима|Весна")]
    [InlineData("old", "Весна|Атлас 100%|Зима")]
    [InlineData("title", "Атлас 100%|Весна|Зима")]
    public void Search_EqualReleaseYears_AppliesSortAndBreaksTiesById(string? sort, string expected)
    {
        var result = manga.Search("  ", sort: sort);
        Assert.Equal(expected.Split('|'), result.Works.Select(x => x.Work.Title));
    }

    [Theory]
    [InlineData("морі", "Фентезі", "ongoing")]
    [InlineData(null, "Фантастика", null)]
    [InlineData(null, null, "hiatus")]
    public void Search_NoMatchingFilters_ReturnsNoWorks(string? q, string? genre, string? status)
    {
        Assert.Empty(manga.Search(q, genre, status).Works);
    }

    [Fact]
    public void Search_MangakasWithAndWithoutWorks_ReturnsCountsInSurnameOrder()
    {
        var rows = mangakas.Search(" ").Mangakas;
        Assert.Equal(new[] { "Араї", "Морі", "Яно" }, rows.Select(x => x.Mangaka.Surname));
        Assert.Equal(new[] { 1, 2, 0 }, rows.Select(x => x.WorkCount));
        Assert.Equal(rows.Select(x => x.Mangaka.Id), mangakas.GetAll().Select(a => a.Id));
    }

    [Theory]
    [InlineData("  АКІ мо ", 1)]
    [InlineData("юкі", 1)]
    [InlineData("відсутній", 0)]
    public void Search_MangakaNameQuery_ReturnsMatchingMangakas(string q, int count)
    {
        Assert.Equal(count, mangakas.Search(q).Mangakas.Count);
    }
}
