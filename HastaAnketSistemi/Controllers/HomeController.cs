using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HastaAnketSistemi.Models;
using Microsoft.EntityFrameworkCore;
using HastaAnketSistemi.Data;

namespace HastaAnketSistemi.Controllers;

public class HomeController : Controller
{
   private readonly ILogger<HomeController> _logger;
private readonly AppDbContext _context;

public HomeController(ILogger<HomeController> logger, AppDbContext context)
{
    _logger = logger;
    _context = context;
}

   public async Task<IActionResult> Index()
{
    var announcements = await _context.Announcements
        .OrderByDescending(a => a.Date)
        .Take(5)
        .ToListAsync();
    return View(announcements);
}   

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
   public async Task<IActionResult> Doktorlarimiz(string? search, int? departmentId)
{
    var query = _context.Doctors.Include(d => d.Department).AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(d => d.FullName.Contains(search));
    }

    if (departmentId.HasValue)
    {
        query = query.Where(d => d.DepartmentId == departmentId.Value);
    }

    var doctors = await query.ToListAsync();

    ViewBag.Departments = await _context.Departments.ToListAsync();
    ViewBag.Search = search;
    ViewBag.SelectedDepartmentId = departmentId;

    return View(doctors);
}
}
