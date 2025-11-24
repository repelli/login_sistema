using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LOGIN_SISTEMA.models;

namespace LOGIN_SISTEMA.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("UsuarioNome") == null)
        {
            return RedirectToAction("Index", "Login");
        }
        // mochilina que carrega as informações para a View
        ViewBag.Usuario = HttpContext.Session.GetString("UsuarioNome");
        return View();
    }
}
