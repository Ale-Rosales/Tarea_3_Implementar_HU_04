using HU04_ASPNETCoreMVC.Data;
using Microsoft.AspNetCore.Mvc;

namespace HU04_ASPNETCoreMVC.Controllers;

public class MenuAdminController : Controller
{
    private readonly ProductRepository _repository;

    public MenuAdminController(ProductRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_repository.GetAll());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        if (!_repository.ToggleStatus(id))
        {
            TempData["Mensaje"] = "No se encontró el producto solicitado.";
            TempData["TipoMensaje"] = "error";
            return RedirectToAction(nameof(Index));
        }

        TempData["Mensaje"] = "El estado del producto se actualizó correctamente.";
        TempData["TipoMensaje"] = "success";
        return RedirectToAction(nameof(Index));
    }
}
