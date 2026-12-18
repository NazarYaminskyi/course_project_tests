using MangaCatalog.Web.Data;
using MangaCatalog.Web.Models;
using MangaCatalog.Web.Services;

namespace MangaCatalog.UnitTests;

public class MangaServiceTests
{
    private readonly FakeRepository repository = new();
    private static readonly MangaRequest Valid = new(7, "  Місто  ", "  Драма ", 1, " Ongoing ", 2020);

    [Fact]
    public void Create_With149Works_SavesThe150thForTheSelectedMangaka()
    {
        repository.WorkCount = 149;
        var service = new MangaService(repository);

        var manga = service.Create(Valid);

        Assert.Same(manga, Assert.Single(repository.Saved));
        Assert.Equal(7, manga.MangakaId);
        Assert.Equal("Місто", manga.Title);
        Assert.Equal("Драма", manga.Genre);
        Assert.Equal("ongoing", manga.Status);
        Assert.Equal(1, manga.VolumesCount);
        Assert.Equal(2020, manga.ReleaseYear);
    }

    [Fact]
    public void Create_AtMangakaLimit_RejectsAnotherWork()
    {
        repository.WorkCount = 150;
        var service = new MangaService(repository);

        Assert.Throws<InvalidOperationException>(() => service.Create(Valid));

        Assert.Empty(repository.Saved);
    }

    [Fact]
    public void Create_UnknownMangaka_DoesNotSave()
    {
        var service = new MangaService(repository);
        var request = Valid with { MangakaId = 8 };

        Assert.Throws<KeyNotFoundException>(() => service.Create(request));

        Assert.Empty(repository.Saved);
    }

    [Theory]
    [InlineData(1, "ongoing")]
    [InlineData(250, "completed")]
    [InlineData(12, "Hiatus")]
    [InlineData(20, "cancelled")]
    public void Create_ValidVolumesAndStatus_SavesWork(int volumes, string status)
    {
        var service = new MangaService(repository);
        var request = Valid with { VolumesCount = volumes, Status = status };

        var manga = service.Create(request);

        Assert.Equal(volumes, manga.VolumesCount);
        Assert.Equal(status.ToLowerInvariant(), manga.Status);
        Assert.Single(repository.Saved);
    }

    public static TheoryData<MangaRequest, string> InvalidRequests => new()
    {
        { Valid with { MangakaId = 0 }, "MangakaId" },
        { Valid with { Title = "  " }, "Title" },
        { Valid with { Genre = "" }, "Genre" },
        { Valid with { VolumesCount = 0 }, "VolumesCount" },
        { Valid with { VolumesCount = 251 }, "VolumesCount" },
        { Valid with { Status = "unknown" }, "Status" },
        { Valid with { ReleaseYear = 1699 }, "ReleaseYear" },
        { Valid with { ReleaseYear = DateTime.UtcNow.Year + 1 }, "ReleaseYear" }
    };

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public void Create_InvalidData_IdentifiesFieldAndDoesNotSave(MangaRequest request, string field)
    {
        var service = new MangaService(repository);

        var error = Assert.ThrowsAny<ArgumentException>(() => service.Create(request));

        Assert.Equal(field, error.ParamName);
        Assert.Empty(repository.Saved);
    }

    [Fact]
    public void GetAll_EmptyCatalog_ReturnsEmptyList()
    {
        Assert.Empty(new MangaService(repository).GetAll());
    }

    [Fact]
    public void GetAllAndGetById_TwoWorks_ReturnBothAndFindSelectedWork()
    {
        repository.SeedWork(1);
        var selected = repository.SeedWork(2);
        var service = new MangaService(repository);

        Assert.Equal(2, service.GetAll().Count);
        Assert.Same(selected, service.GetById(2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void OperationsById_NonPositiveId_ThrowArgumentOutOfRangeException(long id)
    {
        var service = new MangaService(repository);

        Assert.Throws<ArgumentOutOfRangeException>(() => service.GetById(id));
        Assert.Throws<ArgumentOutOfRangeException>(() => service.Update(id, Valid));
        Assert.Throws<ArgumentOutOfRangeException>(() => service.DeleteById(id));
    }

    [Fact]
    public void OperationsById_MissingWork_ThrowKeyNotFoundException()
    {
        var service = new MangaService(repository);

        Assert.Throws<KeyNotFoundException>(() => service.GetById(99));
        Assert.Throws<KeyNotFoundException>(() => service.Update(99, Valid));
        Assert.Throws<KeyNotFoundException>(() => service.DeleteById(99));
        Assert.Empty(repository.Saved);
    }

    [Fact]
    public void Update_SameMangakaAtCapacity_AllowsEditing()
    {
        repository.SeedWork(1);
        repository.WorkCount = 150;
        var service = new MangaService(repository);

        var updated = service.Update(1, Valid with { Status = "Completed" });

        Assert.Same(updated, Assert.Single(repository.Saved));
        Assert.Equal(1, updated.Id);
        Assert.Equal("Місто", updated.Title);
        Assert.Equal("completed", updated.Status);
        Assert.Equal(1, updated.VolumesCount);
        Assert.Equal(2020, updated.ReleaseYear);
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public void Update_InvalidData_PreservesWork(MangaRequest request, string field)
    {
        var original = repository.SeedWork(1);
        var service = new MangaService(repository);

        var error = Assert.ThrowsAny<ArgumentException>(() => service.Update(1, request));

        Assert.Equal(field, error.ParamName);
        Assert.Same(original, Assert.Single(repository.Saved));
    }

    [Fact]
    public void Update_UnknownMangaka_PreservesWork()
    {
        var original = repository.SeedWork(1);
        var service = new MangaService(repository);

        Assert.Throws<KeyNotFoundException>(() => service.Update(1, Valid with { MangakaId = 99 }));

        Assert.Same(original, Assert.Single(repository.Saved));
    }

    [Theory]
    [InlineData(149)]
    [InlineData(150)]
    public void Update_Transfer_ChecksCapacityOfNewMangaka(int count)
    {
        repository.Add(new Mangaka(1970, 1990) { Id = 9, Name = "Рі", Surname = "Іто" });
        var original = repository.SeedWork(1, 9);
        repository.WorkCount = count;
        var service = new MangaService(repository);

        if (count == 150)
        {
            Assert.Throws<InvalidOperationException>(() => service.Update(1, Valid));
            Assert.Same(original, Assert.Single(repository.Saved));
        }
        else
        {
            service.Update(1, Valid);
            Assert.Equal(7, Assert.Single(repository.Saved).MangakaId);
        }
    }

    [Fact]
    public void DeleteById_MultipleWorks_RemovesOnlySelectedWork()
    {
        repository.SeedWork(1);
        var other = repository.SeedWork(2);

        new MangaService(repository).DeleteById(1);

        Assert.Same(other, Assert.Single(repository.Saved));
    }

    [Fact]
    public void DeleteAll_ExistingWorks_RemovesWorksAndPreservesMangakas()
    {
        repository.SeedWork(1);
        repository.SeedWork(2);

        new MangaService(repository).DeleteAll();

        Assert.Empty(repository.Saved);
        Assert.Single(repository.Mangakas);
    }
}
