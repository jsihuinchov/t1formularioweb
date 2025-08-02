using Microsoft.AspNetCore.Mvc;
using t1formularioweb.Models;

namespace t1formularioweb.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Player jugador)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Mensaje = $"Gracias {jugador.Nombre} por haberte registrado a nuestro juego de LOL";
                return View("RegistroExitoso", jugador);
            }
            return View(jugador);
        }
    }
}