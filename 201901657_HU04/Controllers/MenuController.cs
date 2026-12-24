using HU04_ASPNETCoreMVC.Data;
using Microsoft.AspNetCore.Mvc;

namespace HU04_ASPNETCoreMVC.Controllers;

public class MenuController : Controller
{
    private readonly ProductRepository _repository;

    public MenuController(ProductRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        var activeProducts = _repository.GetActive();
        return View(activeProducts);
    }
}
