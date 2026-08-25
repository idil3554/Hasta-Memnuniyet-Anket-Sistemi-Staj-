using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using HastaAnketSistemi.Data;
using HastaAnketSistemi.Models;
using Microsoft.EntityFrameworkCore;

namespace HastaAnketSistemi.Controllers
{
    [Authorize(Roles = "Doktor")]
    public class DoktorController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AppDbContext _context;

        public DoktorController(UserManager<IdentityUser> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult YeniHasta()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> YeniHasta(string fullName, string username, string password)
        {
            // Kullanıcı adı zaten var mı kontrol et
            var existing = await _userManager.FindByNameAsync(username);
            if (existing != null)
            {
                ViewBag.Error = "Bu kullanıcı adı zaten kullanılıyor.";
                return View();
            }

            var newUser = new IdentityUser
            {
                UserName = username,
                Email = username + "@hasta.local", // Identity email istiyor, gerçek email olmadığı için placeholder
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(newUser, password);

            if (!result.Succeeded)
            {
                ViewBag.Error = string.Join(", ", result.Errors.Select(e => e.Description));
                return View();
            }

            await _userManager.AddToRoleAsync(newUser, "Hasta");

            var patient = new Patient
            {
                FullName = fullName,
                IdentityUserId = newUser.Id
            };
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            ViewBag.Success = $"{fullName} adlı hasta oluşturuldu. Kullanıcı adı: {username}";
            return View();
        }
        public async Task<IActionResult> HastaListesi()
{
    var patients = await _context.Patients
        .OrderByDescending(p => p.CreatedAt)
        .ToListAsync();

    return View(patients);
}
    }
}