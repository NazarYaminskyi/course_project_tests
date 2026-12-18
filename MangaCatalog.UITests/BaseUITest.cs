using MangaCatalog.Web.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace MangaCatalog.UITests;

public abstract class BaseUITest : IAsyncLifetime
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private Microsoft.AspNetCore.Builder.WebApplication app = null!;
    protected ChromeDriver Browser { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await connection.OpenAsync();
        // Вбудована lower() у SQLite змінює регістр лише для ASCII.
        connection.CreateFunction<string, string>("lower", text => text.ToLowerInvariant());
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../MangaCatalog.Web"));
        app = Program.CreateApp(["--urls", "http://127.0.0.1:0", "--environment", "Testing",
            "--contentRoot", root], options => options.UseSqlite(connection));
        using var scope = app.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<CatalogDbContext>().Database.EnsureCreated();
        await app.StartAsync();
        var options = new ChromeOptions();
        options.AddArguments("--headless=new", "--window-size=1360,940");
        Browser = new ChromeDriver(options);
        Go("/");
    }

    public async Task DisposeAsync()
    {
        Browser?.Dispose();
        if (app != null) await app.DisposeAsync();
        await connection.DisposeAsync();
    }

    protected void Screenshot(string name)
    {
        if (Environment.GetEnvironmentVariable("CATALOG_SCREENSHOTS") is not { Length: > 0 } folder) return;
        Directory.CreateDirectory(folder);
        Browser.GetScreenshot().SaveAsFile(Path.Combine(folder, name + ".png"));
    }

    protected void Go(string path) => Browser.Navigate().GoToUrl(app.Urls.Single() + path);
    protected IWebElement El(string selector) => Browser.FindElement(By.CssSelector(selector));
    protected void Fill(string id, string text)
    {
        var input = El("#" + id);
        input.Clear();
        input.SendKeys(text);
        Assert.Equal(text, input.GetDomProperty("value"));
    }
    protected void Choose(string name, string value) =>
        new SelectElement(El($"select[name='{name}']")).SelectByValue(value);
    private void WaitForNavigation(IWebElement previous)
    {
        new WebDriverWait(Browser, TimeSpan.FromSeconds(8)).Until(_ =>
        {
            try { previous.GetDomProperty("lang"); return false; }
            catch (StaleElementReferenceException) { return true; }
        });
    }

    protected void Follow(string selector)
    {
        var previous = El("html");
        El(selector).Click();
        WaitForNavigation(previous);
    }

    protected void Save() => Follow(".editor button");
    protected void Delete()
    {
        var previous = El("html");
        El(".danger").Click();
        Browser.SwitchTo().Alert().Accept();
        WaitForNavigation(previous);
    }
    protected void AddMangaka(string year = "2000", string name = "Акі", string surname = "Морі")
    {
        Go("/Mangaka/Edit");
        Fill("Name", name);
        Fill("Surname", surname);
        Fill("BirthYear", "1980");
        Fill("DebutYear", year);
        Save();
    }
    protected void AddWork(string title, string year, string status = "ongoing")
    {
        Go("/Manga/Edit");
        Fill("Title", title);
        new SelectElement(El("#MangakaId")).SelectByIndex(1);
        Fill("Genre", "Драма");
        Fill("VolumesCount", "2");
        Choose("Status", status);
        Fill("ReleaseYear", year);
        Save();
    }
}
