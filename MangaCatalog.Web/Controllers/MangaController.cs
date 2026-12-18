using MangaCatalog.Web.Data;
using MangaCatalog.Web.Models;
using MangaCatalog.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MangaCatalog.Web.Controllers;

public class MangaController(MangaService manga, MangakaService mangakas) : CatalogController
{
    [HttpGet]
    public IActionResult Index(string? q = null, string? genre = null, string? status = null, string? sort = null) =>
        View(manga.Search(q, genre, status, sort));

    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });

    public IActionResult Details(long id) => Read(() =>
    {
        var work = manga.GetById(id);
        return View(new WorkPage(work, mangakas.GetById(work.MangakaId)));
    });

    private IActionResult Form(MangaRequest? request)
    {
        ViewBag.Mangakas = mangakas.GetAll().ToArray();
        return View("Edit", request);
    }

    [HttpGet]
    public IActionResult Edit(long? id) => Read(() =>
    {
        if (id == null) return Form(null);
        var m = manga.GetById(id.Value);
        return Form(new MangaRequest(m.MangakaId, m.Title, m.Genre, m.VolumesCount, m.Status, m.ReleaseYear));
    });

    [HttpPost]
    public IActionResult Edit(long? id, MangaRequest request) =>
        Save(() => (id.HasValue ? manga.Update(id.Value, request) : manga.Create(request)).Id,
            () => Form(request));

    [HttpPost]
    public IActionResult Delete(long id) => Read(() =>
    {
        manga.DeleteById(id);
        TempData["Message"] = "Манґу видалено.";
        return RedirectToAction(nameof(Index));
    });
}
