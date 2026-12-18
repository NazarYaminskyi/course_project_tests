using MangaCatalog.Web.Data;
using MangaCatalog.Web.Models;
using MangaCatalog.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MangaCatalog.Web.Controllers;

public class MangakaController(MangakaService mangakas) : CatalogController
{
    public IActionResult Index(string? q) => View(mangakas.Search(q));

    public IActionResult Details(long id) => Read(() =>
        View(new MangakaPage(mangakas.GetById(id), mangakas.GetAllMangasByMangaka(id))));

    [HttpGet]
    public IActionResult Edit(long? id) => Read(() =>
    {
        if (id == null) return View();
        var a = mangakas.GetById(id.Value);
        return View(new MangakaRequest(a.Name, a.Surname, a.BirthYear, a.DebutYear));
    });

    [HttpPost]
    public IActionResult Edit(long? id, MangakaRequest request) =>
        Save(() => (id.HasValue ? mangakas.Update(id.Value, request) : mangakas.Create(request)).Id,
            () => View(request));

    [HttpPost]
    public IActionResult Delete(long id) => Read(() =>
    {
        if (mangakas.GetAllMangasByMangaka(id).Count > 0)
        {
            TempData["Error"] = "Спочатку видали твори манґаки або передай їх іншому манґаці.";
            return RedirectToAction(nameof(Details), new { id });
        }
        mangakas.DeleteById(id);
        TempData["Message"] = "Манґаку видалено.";
        return RedirectToAction(nameof(Index));
    });
}
