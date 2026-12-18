namespace MangaCatalog.Web.Models;

public sealed class Mangaka
{
    public long Id { get; init; }

    public required string Name
    {
        get;
        init => field = CatalogRules.RequiredText(value, nameof(Name));
    }

    public required string Surname
    {
        get;
        init => field = CatalogRules.RequiredText(value, nameof(Surname));
    }

    public int BirthYear { get; }
    public int DebutYear { get; }

    public Mangaka(int birthYear, int debutYear)
    {
        BirthYear = CatalogRules.Year(birthYear, nameof(BirthYear));
        DebutYear = CatalogRules.Year(debutYear, nameof(DebutYear));
        if (DebutYear - BirthYear < 10)
            throw new ArgumentException("Між народженням і дебютом має минути щонайменше 10 років.",
                nameof(DebutYear));
    }
}
