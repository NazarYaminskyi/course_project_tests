using OpenQA.Selenium;

namespace MangaCatalog.UITests;

public class MangaUITests : BaseUITest
{
    [Fact]
    public void OpenCatalog_MobileWithoutMangakas_ShowsHowToAddFirstMangaka()
    {
        Assert.Equal("Каталог манґи", El("h1").Text);
        Assert.NotEqual("none", El(".hero").GetCssValue("background-image"));
        Browser.Manage().Window.Size = new System.Drawing.Size(390, 844);
        Screenshot("mobile");
        Assert.True((bool)Browser.ExecuteScript("return document.documentElement.scrollWidth <= innerWidth")!);
        Follow(".hero a");
        Assert.Contains("спочатку створи манґаку", El("main").Text);
    }

    [Fact]
    public void ManageManga_ValidData_CreatesUpdatesAndDeletesWork()
    {
        AddMangaka();
        AddWork("Місто", "2010");
        Assert.Equal("Місто", El("h1").Text);
        Follow(".actions a");
        Fill("Title", "Місто вночі");
        Choose("Status", "completed");
        Save();
        Screenshot("details");
        Assert.Contains("Завершено", El("dl").Text);
        Assert.Equal("Місто вночі", El("h1").Text);
        Delete();
        Assert.Contains("видалено", El("[role=status]").Text);
        Assert.Empty(Browser.FindElements(By.TagName("article")));
    }

    [Fact]
    public void EditManga_TooManyVolumes_ShowsErrorAndPreservesOriginalCount()
    {
        AddMangaka();
        AddWork("Місто", "2010");
        Follow(".actions a");
        Fill("VolumesCount", "251");
        El(".editor button").Click();
        Assert.False((bool)Browser.ExecuteScript("return document.querySelector('#VolumesCount').checkValidity()")!);
        Browser.ExecuteScript("document.querySelector('.editor form').noValidate=true");
        Save();
        Assert.Contains("250", El("[role=alert]").Text);
        Go("/");
        Follow(".card");
        Assert.Equal("2", Browser.FindElements(By.TagName("dd"))[1].Text);
    }

    [Fact]
    public void SearchCatalog_MangakaWithFilters_ReturnsSortedMatchingWorks()
    {
        AddMangaka();
        AddWork("Острів", "2018");
        AddWork("Ліс", "2005", "completed");
        Go("/");
        Screenshot("catalog");
        Assert.Equal("Острів", El(".card h3").Text);
        El("[name=q]").SendKeys("морі");
        Choose("sort", "old");
        Follow(".filters button");
        Assert.Equal("Ліс", El(".card h3").Text);
        Choose("genre", "Драма");
        Choose("status", "ongoing");
        Follow(".filters button");
        Assert.Single(Browser.FindElements(By.TagName("article")));
        Assert.Equal("Острів", El(".card h3").Text);
        El("[name=q]").SendKeys("zzz");
        Follow(".filters button");
        Assert.Contains("Нічого не знайдено", El(".empty").Text);
    }

    [Fact]
    public void SearchCatalog_TitleQueryThenReset_RestoresAllWorks()
    {
        AddMangaka();
        AddWork("Зимовий ліс", "2010");
        AddWork("Острів", "2018");
        Follow("nav a[href='/']");

        El("[name=q]").SendKeys("ЛІС");
        Follow(".filters button");

        Assert.Equal("Зимовий ліс", Assert.Single(Browser.FindElements(By.CssSelector(".card h3"))).Text);
        Follow(".filters a");
        Assert.Equal(2, Browser.FindElements(By.CssSelector(".card")).Count);
        Assert.Empty(El("[name=q]").GetDomProperty("value")!);
    }
}
