namespace MangaCatalog.Web.Data;

public sealed record MangaRequest(long MangakaId, string Title, string Genre,
    int VolumesCount, string Status, int ReleaseYear);
