using MangaCatalog.Web.Data;
using MangaCatalog.Web.Services;

namespace MangaCatalog.UnitTests;

public class CatalogWorkflowTests
{
    [Fact]
    public void DeleteMangaka_TwoDistinctWorks_BlocksDeletionUntilBothAreRemoved()
    {
        var repository = new FakeRepository();
        var mangakas = new MangakaService(repository);
        var mangas = new MangaService(repository);

        var mangaka = mangakas.Create(new MangakaRequest("Юкі", "Сато", 1980, 2000));
        Assert.True(mangaka.Id > 0);
        var request = new MangaRequest(mangaka.Id, "Місто", "Драма", 1, "ongoing", 2010);
        var first = mangas.Create(request);
        var second = mangas.Create(request with { Title = "Острів" });

        Assert.True(first.Id > 0);
        Assert.True(second.Id > 0);
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(2, mangakas.GetAllMangasByMangaka(mangaka.Id).Count);
        mangas.DeleteById(first.Id);
        Assert.Throws<InvalidOperationException>(() => mangakas.DeleteById(mangaka.Id));
        mangas.DeleteById(second.Id);
        mangakas.DeleteById(mangaka.Id);
        Assert.Throws<KeyNotFoundException>(() => mangakas.GetById(mangaka.Id));
    }
}
