using MangaCatalog.Web.Data;
using MangaCatalog.Web.Services;
using Microsoft.EntityFrameworkCore;

public class Program
{
    public static void Main(string[] args) => CreateApp(args).Run();

    public static WebApplication CreateApp(string[] args, Action<DbContextOptionsBuilder>? configureDatabase = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            ApplicationName = typeof(Program).Assembly.GetName().Name
        });
        builder.Services.AddControllersWithViews(o => o.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
        builder.Services.AddDbContext<CatalogDbContext>(configureDatabase ?? (options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("Catalog")
                ?? throw new InvalidOperationException("Налаштуйте ConnectionStrings:Catalog."))));
        builder.Services.AddScoped<IMangaRepository, MangaRepository>();
        builder.Services.AddScoped<IMangakaRepository, MangakaRepository>();
        builder.Services.AddScoped<MangaService>();
        builder.Services.AddScoped<MangakaService>();

        var app = builder.Build();
        if (app.Environment.IsProduction())
        {
            app.UseExceptionHandler("/Manga/Error");
            app.UseHsts();
        }

        if (!app.Environment.IsEnvironment("Testing"))
            app.UseHttpsRedirection();

        app.UseRouting();
        app.UseAuthorization();
        app.UseStaticFiles();
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Manga}/{action=Index}/{id?}");

        return app;
    }
}
