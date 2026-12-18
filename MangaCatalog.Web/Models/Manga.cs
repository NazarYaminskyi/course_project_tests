namespace MangaCatalog.Web.Models;

public sealed class Manga
{
    public long Id { get; init; }

    public required long MangakaId
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(MangakaId));
            field = value;
        }
    }

    public required string Title
    {
        get;
        init => field = CatalogRules.RequiredText(value, nameof(Title));
    }

    public required string Genre
    {
        get;
        init => field = CatalogRules.RequiredText(value, nameof(Genre));
    }

    public required int VolumesCount
    {
        get;
        init
        {
            if (value is < 1 or > 250)
                throw new ArgumentOutOfRangeException(nameof(VolumesCount), "Допустимо від 1 до 250 томів.");
            field = value;
        }
    }

    public required string Status
    {
        get;
        init
        {
            var status = CatalogRules.RequiredText(value, nameof(Status)).ToLowerInvariant();
            if (status is not ("ongoing" or "completed" or "hiatus" or "cancelled"))
                throw new ArgumentException("Невідомий статус публікації.", nameof(Status));
            field = status;
        }
    }

    public required int ReleaseYear
    {
        get;
        init => field = CatalogRules.Year(value, nameof(ReleaseYear));
    }
}
