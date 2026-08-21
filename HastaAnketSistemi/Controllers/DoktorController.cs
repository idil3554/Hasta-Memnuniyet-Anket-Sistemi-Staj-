using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HastaAnketSistemi.Controllers
{
    [Authorize(Roles = "Doktor")]
    public class DoktorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}