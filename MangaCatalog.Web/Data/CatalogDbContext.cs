using MangaCatalog.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MangaCatalog.Web.Data;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Manga> Mangas => Set<Manga>();
    public DbSet<Mangaka> Mangakas => Set<Mangaka>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        var mangaka = builder.Entity<Mangaka>();
        mangaka.ToTable("mangakas", table =>
            table.HasCheckConstraint("ck_debut", "\"BirthYear\" >= 1700 AND \"DebutYear\" >= \"BirthYear\" + 10"));
        mangaka.Property(a => a.BirthYear);
        mangaka.Property(a => a.DebutYear);

        var manga = builder.Entity<Manga>();
        manga.ToTable("mangas", table =>
        {
            table.HasCheckConstraint("ck_volumes", "\"VolumesCount\" BETWEEN 1 AND 250");
            table.HasCheckConstraint("ck_status", "\"Status\" IN ('ongoing','completed','hiatus','cancelled')");
            table.HasCheckConstraint("ck_release_year", "\"ReleaseYear\" >= 1700");
        });
        manga.HasOne<Mangaka>().WithMany().HasForeignKey(m => m.MangakaId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    // Сервіси повертають новий екземпляр під час редагування.
    internal T Save<T>(T entity, EntityState state) where T : class
    {
        var entry = Entry(entity);
        entry.State = state;
        try
        {
            SaveChanges();
            return entity;
        }
        finally
        {
            entry.State = EntityState.Detached;
        }
    }
}
