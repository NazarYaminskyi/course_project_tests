using MangaCatalog.Web.Data;
using MangaCatalog.Web.Models;
using MangaCatalog.Web.Services;

namespace MangaCatalog.UnitTests;

public class MangakaServiceTests
{
    private readonly FakeRepository repository = new();
    private readonly MangakaService service;
    private static readonly MangakaRequest Valid = new("  Юкі ", "  Сато ", 1990, 2000);

    public MangakaServiceTests() => service = new MangakaService(repository);

    [Fact]
    public void Create_DebutAtTen_TrimsNamesAndSaves()
    {
        var mangaka = service.Create(Valid);

        Assert.Contains(mangaka, repository.Mangakas);
        Assert.Equal("Юкі", mangaka.Name);
        Assert.Equal("Сато", mangaka.Surname);
        Assert.Equal(1990, mangaka.BirthYear);
        Assert.Equal(2000, mangaka.DebutYear);
    }

    public static TheoryData<MangakaRequest, string> InvalidRequests => new()
    {
        { Valid with { Name = " " }, "Name" },
        { Valid with { Surname = "" }, "Surname" },
        { Valid with { BirthYear = 1699 }, "BirthYear" },
        { Valid with { BirthYear = DateTime.UtcNow.Year + 1 }, "BirthYear" },
        { Valid with { DebutYear = 1999 }, "DebutYear" },
        { Valid with { DebutYear = DateTime.UtcNow.Year + 1 }, "DebutYear" }
    };

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public void Create_InvalidData_DoesNotSave(MangakaRequest request, string field)
    {
        var error = Assert.ThrowsAny<ArgumentException>(() => service.Create(request));

        Assert.Equal(field, error.ParamName);
        Assert.Single(repository.Mangakas);
    }

    [Fact]
    public void Update_MangakaWithWorks_ChangesDetailsAndPreservesWorks()
    {
        var work = repository.SeedWork(1);

        var mangaka = service.Update(7, Valid);

        Assert.Equal(7, mangaka.Id);
        Assert.Equal("Юкі", mangaka.Name);
        Assert.Equal("Сато", mangaka.Surname);
        Assert.Equal(1990, mangaka.BirthYear);
        Assert.Equal(2000, mangaka.DebutYear);
        Assert.Same(mangaka, Assert.Single(repository.Mangakas));
        Assert.Same(work, Assert.Single(repository.GetWorks(7)));
    }

    [Fact]
    public void Update_InvalidDebut_LeavesOriginalUnchanged()
    {
        var original = repository.FindMangaka(7);

        Assert.ThrowsAny<ArgumentException>(() => service.Update(7, Valid with { DebutYear = 1991 }));

        Assert.Same(original, repository.FindMangaka(7));
    }

    [Fact]
    public void GetAllAndGetById_TwoMangakas_ReturnBothAndFindSelectedMangaka()
    {
        repository.Add(new Mangaka(1970, 1990) { Id = 9, Name = "Рі", Surname = "Іто" });

        Assert.Equal(2, service.GetAll().Count);
        Assert.Equal("Іто", service.GetById(9).Surname);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void OperationsById_NonPositiveId_ThrowArgumentOutOfRangeException(long id)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => service.GetById(id));
        Assert.Throws<ArgumentOutOfRangeException>(() => service.Update(id, Valid));
        Assert.Throws<ArgumentOutOfRangeException>(() => service.DeleteById(id));
        Assert.Throws<ArgumentOutOfRangeException>(() => service.GetAllMangasByMangaka(id));
    }

    [Fact]
    public void OperationsById_MissingMangaka_ThrowKeyNotFoundException()
    {
        Assert.Throws<KeyNotFoundException>(() => service.GetById(99));
        Assert.Throws<KeyNotFoundException>(() => service.Update(99, Valid));
        Assert.Throws<KeyNotFoundException>(() => service.DeleteById(99));
        Assert.Throws<KeyNotFoundException>(() => service.GetAllMangasByMangaka(99));
        Assert.Single(repository.Mangakas);
    }

    [Fact]
    public void GetAllMangasByMangaka_MultipleMangakas_ReturnsOnlySelectedMangakasWorks()
    {
        repository.Add(new Mangaka(1970, 1990) { Id = 9, Name = "Рі", Surname = "Іто" });
        var selected = repository.SeedWork(1);
        repository.SeedWork(2, 9);

        Assert.Same(selected, Assert.Single(service.GetAllMangasByMangaka(7)));
    }

    [Fact]
    public void DeleteById_NoWorks_RemovesMangaka()
    {
        service.DeleteById(7);

        Assert.Empty(repository.Mangakas);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Delete_WithWorks_PreservesMangakaAndWorks(bool all)
    {
        repository.SeedWork(1);

        Assert.Throws<InvalidOperationException>(() =>
        {
            if (all) service.DeleteAll();
            else service.DeleteById(7);
        });

        Assert.Single(repository.Mangakas);
        Assert.Single(repository.Saved);
    }

    [Fact]
    public void DeleteAll_NoWorks_ClearsMangakas()
    {
        service.DeleteAll();

        Assert.Empty(repository.Mangakas);
    }
}
