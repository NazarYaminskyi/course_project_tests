using OpenQA.Selenium;

namespace MangaCatalog.UITests;

public class MangakaUITests : BaseUITest
{
    [Fact]
    public void ManageMangaka_ValidData_CreatesUpdatesAndDeletesProfile()
    {
        AddMangaka();
        Assert.Equal("Акі Морі", El("h1").Text);
        Follow(".actions a");
        Fill("Surname", "Сато");
        Save();
        Assert.Equal("Акі Сато", El("h1").Text);
        Go("/Mangaka");
        El("[name=q]").SendKeys("сато");
        Follow(".filters button");
        Assert.Contains("Акі Сато", El(".person").Text);
        Follow(".person");
        Delete();
        Assert.Empty(Browser.FindElements(By.CssSelector(".person")));
        Assert.Contains("видалено", El("[role=status]").Text);
    }

    [Fact]
    public void CreateMangaka_EarlyDebut_ShowsErrorAndPreservesFields()
    {
        AddMangaka("1989");
        Screenshot("invalid-debut");
        Assert.Contains("10 років", El("[role=alert]").Text);
        Assert.Equal("Морі", El("#Surname").GetDomProperty("value"));
        Go("/Mangaka");
        Assert.Empty(Browser.FindElements(By.CssSelector(".person")));
    }

    [Fact]
    public void DeleteMangaka_LinkedWorks_BlocksDeletionAndPreservesWork()
    {
        AddMangaka();
        AddWork("Місто", "2010");
        Follow(".detail a[href^='/Mangaka/Details/']");
        Assert.Equal("Акі Морі", El("h1").Text);

        Delete();

        Screenshot("protected-mangaka");
        Assert.Contains("твори манґаки", El("[role=alert]").Text);
        Assert.Equal("Місто", El(".card h3").Text);
        Follow(".card");
        Assert.Equal("Місто", El("h1").Text);
    }

    [Fact]
    public void SearchMangakas_NameQueryThenReset_FiltersAndRestoresSurnameOrder()
    {
        AddMangaka();
        AddMangaka(name: "Юкі", surname: "Араї");
        Follow("nav a[href='/Mangaka']");
        Assert.Equal("Манґаки", El("h1").Text);
        Assert.Equal("Юкі Араї", El(".person h3").Text);

        El("[name=q]").SendKeys("акі");
        Follow(".filters button");
        Assert.Equal("Акі Морі", Assert.Single(Browser.FindElements(By.CssSelector(".person h3"))).Text);

        El("[name=q]").SendKeys("zzz");
        Follow(".filters button");
        Assert.Contains("Манґак не знайдено", El(".empty").Text);
        Follow(".filters a");
        Assert.Equal(2, Browser.FindElements(By.CssSelector(".person")).Count);
    }

    [Fact]
    public void OpenProfile_MultipleMangakas_ShowsOnlyOwnWorks()
    {
        AddMangaka();
        AddWork("Місто", "2010");
        AddWork("Острів", "2015");
        AddMangaka(name: "Юкі", surname: "Сато");

        Assert.Empty(Browser.FindElements(By.CssSelector(".card")));
        Assert.Equal("0", El("h2 em").Text);
        Follow("nav a[href='/Mangaka']");
        Assert.Contains("Творів 2", El(".person").Text);
        Follow(".person");
        Assert.Equal("Акі Морі", El("h1").Text);
        Assert.Equal("2", El("h2 em").Text);
        Assert.Equal(new[] { "Місто", "Острів" },
            Browser.FindElements(By.CssSelector(".card h3")).Select(card => card.Text));
    }
}
