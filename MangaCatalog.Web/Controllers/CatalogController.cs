using MangaCatalog.Web.Models;
using MangaCatalog.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MangaCatalog.Web.Controllers;

public abstract class CatalogController : Controller
{
    protected IActionResult Read(Func<IActionResult> action)
    {
        try { return action(); }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (ArgumentOutOfRangeException) { return NotFound(); }
    }

    protected IActionResult Save(Func<long> save, Func<IActionResult> form)
    {
        if (!ModelState.IsValid)
            ModelState.AddModelError("", "Заповни всі поля та перевір числові значення.");
        else
        {
            try
            {
                var id = save();
                TempData["Message"] = "Зміни збережено.";
                return RedirectToAction("Details", new { id });
            }
            catch (ArgumentException e)
            {
                ModelState.AddModelError("", e.ParamName switch
                {
                    "BirthYear" or "ReleaseYear" => "Вкажи рік від 1700 до поточного.",
                    "DebutYear" => "Дебют має бути щонайменше через 10 років після народження і не в майбутньому.",
                    "VolumesCount" => "Кількість томів має бути від 1 до 250.",
                    "MangakaId" => "Вибери манґаку.",
                    _ => "Перевір обов’язкові поля та статус."
                });
            }
            catch (KeyNotFoundException)
            {
                ModelState.AddModelError("", "Запис не знайдено.");
            }
            catch (InvalidOperationException e) when (e.Message.StartsWith("Манґака вже має", StringComparison.Ordinal))
            {
                ModelState.AddModelError("", e.Message);
            }
        }
        return form();
    }
}

