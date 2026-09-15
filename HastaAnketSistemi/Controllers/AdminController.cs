using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HastaAnketSistemi.Data;
using HastaAnketSistemi.Models;
using Microsoft.AspNetCore.Identity;

namespace HastaAnketSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(AppDbContext context, UserManager<IdentityUser> userManager)
{
    _context = context;
    _userManager = userManager;
}

        public IActionResult Index()
        {
            return View();
        }

        // ---- BÖLÜMLER ----

      public async Task<IActionResult> Departments(string? lastCategory)
{
    var departments = await _context.Departments.ToListAsync();
    ViewBag.LastCategory = lastCategory;
    return View(departments);
}

[HttpPost]
public async Task<IActionResult> AddDepartment(string name, string category)
{
    if (!string.IsNullOrWhiteSpace(name))
    {
        _context.Departments.Add(new Department { Name = name, Category = category });
        await _context.SaveChangesAsync();
    }
    return RedirectToAction("Departments", new { lastCategory = category });
}

        // ---- DOKTORLAR ----

   public async Task<IActionResult> Doctors(string? search)
{
    var query = from d in _context.Doctors
                join u in _context.Users on d.IdentityUserId equals u.Id into userJoin
                from u in userJoin.DefaultIfEmpty()
                select new DoctorViewModel
                {
                    Id = d.Id,
                    FullName = d.FullName,
                    DepartmentName = d.Department != null ? d.Department.Name : "",
                    Email = u != null ? u.Email : "",
                    InitialPassword = d.InitialPassword
                };

    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(d => d.FullName.Contains(search) || d.DepartmentName.Contains(search));
    }

    var doctors = await query.ToListAsync();

    ViewBag.Departments = await _context.Departments.ToListAsync();
    ViewBag.Search = search;
    return View(doctors);
}

       [HttpPost]
public async Task<IActionResult> AddDoctor(string fullName, int departmentId, string email, string password)
{
    if (!string.IsNullOrWhiteSpace(fullName) && !string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
    {
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing == null)
        {
            var identityUser = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(identityUser, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(identityUser, "Doktor");

                _context.Doctors.Add(new Doctor
                {
                    FullName = fullName,
                    DepartmentId = departmentId,
                    IdentityUserId = identityUser.Id,
                    InitialPassword = password
                });
                await _context.SaveChangesAsync();
            }
        }
    }
    return RedirectToAction("Doctors");
}
// ---- ANKETLER ----

public async Task<IActionResult> Surveys()
{
    var surveys = await _context.Surveys.Include(s => s.Department).ToListAsync();
    ViewBag.Departments = await _context.Departments.ToListAsync();
    return View(surveys);
}

[HttpPost]
public async Task<IActionResult> AddSurvey(string title, string description)
{
    if (!string.IsNullOrWhiteSpace(title))
    {
        _context.Surveys.Add(new Survey
        {
            Title = title,
            Description = description,
            IsActive = true
        });
        await _context.SaveChangesAsync();
    }
    return RedirectToAction("Surveys");
}

public async Task<IActionResult> SurveyDetail(int id, string? search)
{
    var survey = await _context.Surveys
        .Include(s => s.Questions)
        .FirstOrDefaultAsync(s => s.Id == id);

    if (survey == null) return NotFound();

    if (!string.IsNullOrWhiteSpace(search))
    {
        survey.Questions = survey.Questions
            .Where(q => q.Text.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    ViewBag.Search = search;
    return View(survey);
}

[HttpPost]
public async Task<IActionResult> AddQuestion(int surveyId, string text, QuestionType type, bool isRequired)
{
    var maxOrder = await _context.Questions
        .Where(q => q.SurveyId == surveyId)
        .Select(q => (int?)q.OrderIndex)
        .MaxAsync() ?? 0;

    _context.Questions.Add(new Question
    {
        SurveyId = surveyId,
        Text = text,
        Type = type,
        IsRequired = isRequired,
        OrderIndex = maxOrder + 1
    });
    await _context.SaveChangesAsync();

    return RedirectToAction("SurveyDetail", new { id = surveyId });
}

public async Task<IActionResult> Sonuclar()
{
    var questions = await _context.Questions
        .Include(q => q.Survey)
        .OrderBy(q => q.OrderIndex)
        .ToListAsync();

    var ratingQuestions = questions.Where(q => q.Type == QuestionType.Rating).ToList();
    var textQuestions = questions.Where(q => q.Type == QuestionType.Text).ToList();

    // Genel ortalamalar (her puanlama sorusu için)
    var genelOrtalamalar = new List<(string SoruMetni, double Ortalama, int YanitSayisi)>();
    foreach (var q in ratingQuestions)
    {
        var values = await _context.Answers
            .Where(a => a.QuestionId == q.Id && a.RatingValue != null)
            .Select(a => a.RatingValue!.Value)
            .ToListAsync();

        genelOrtalamalar.Add((q.Text, values.Any() ? values.Average() : 0, values.Count));
    }

    // Doktor bazlı ortalamalar
    var doctorStats = await (
        from resp in _context.SurveyResponses
        where resp.DoctorId != null
        join doc in _context.Doctors on resp.DoctorId equals doc.Id
        select new { resp.Id, resp.DoctorId, DoctorName = doc.FullName }
    ).Distinct().ToListAsync();

    var doktorBazliSonuclar = new List<(string DoktorAdi, double Ortalama, int YanitSayisi)>();
    foreach (var grp in doctorStats.GroupBy(d => new { d.DoctorId, d.DoctorName }))
    {
        var responseIds = grp.Select(g => g.Id).ToList();

        var values = await _context.Answers
            .Where(a => responseIds.Contains(a.SurveyResponseId)
                     && a.RatingValue != null
                     && ratingQuestions.Select(q => q.Id).Contains(a.QuestionId))
            .Select(a => a.RatingValue!.Value)
            .ToListAsync();

        doktorBazliSonuclar.Add((grp.Key.DoctorName, values.Any() ? values.Average() : 0, responseIds.Count));
    }

    // Yorumlar (açık uçlu cevaplar)
    var yorumlar = new List<string>();
    foreach (var q in textQuestions)
    {
        var texts = await _context.Answers
            .Where(a => a.QuestionId == q.Id && a.TextValue != null && a.TextValue != "")
            .Select(a => a.TextValue!)
            .ToListAsync();
        yorumlar.AddRange(texts);
    }

    ViewBag.GenelOrtalamalar = genelOrtalamalar;
    ViewBag.DoktorBazliSonuclar = doktorBazliSonuclar.OrderByDescending(d => d.Ortalama).ToList();
    ViewBag.Yorumlar = yorumlar;
    ViewBag.ToplamYanitSayisi = await _context.SurveyResponses.CountAsync();

    return View();
}

public async Task<IActionResult> Hastalar()
{
    var patients = await _context.Patients
        .OrderByDescending(p => p.CreatedAt)
        .ToListAsync();

    return View(patients);
}
// ---- ANKET DÜZENLE / SİL ----

[HttpPost]
public async Task<IActionResult> DeleteSurvey(int id)
{
    var survey = await _context.Surveys.FindAsync(id);
    if (survey != null)
    {
        _context.Surveys.Remove(survey); // ilişkili sorular/cevaplar da otomatik silinir (cascade)
        await _context.SaveChangesAsync();
    }
    return RedirectToAction("Surveys");
}

[HttpGet]
public async Task<IActionResult> EditSurvey(int id)
{
    var survey = await _context.Surveys.FindAsync(id);
    if (survey == null) return NotFound();

    ViewBag.Departments = await _context.Departments.ToListAsync();
    return View(survey);
}

[HttpPost]
public async Task<IActionResult> EditSurvey(int id, string title, string description, bool isActive)
{
    var survey = await _context.Surveys.FindAsync(id);
    if (survey == null) return NotFound();

    survey.Title = title;
    survey.Description = description;
    survey.IsActive = isActive;

    await _context.SaveChangesAsync();
    return RedirectToAction("Surveys");
}

// ---- SORU DÜZENLE / SİL ----

[HttpPost]
public async Task<IActionResult> DeleteQuestion(int id, int surveyId)
{
    var question = await _context.Questions.FindAsync(id);
    if (question != null)
    {
        _context.Questions.Remove(question);
        await _context.SaveChangesAsync();
    }
    return RedirectToAction("SurveyDetail", new { id = surveyId });
}

[HttpGet]
public async Task<IActionResult> EditQuestion(int id)
{
    var question = await _context.Questions.FindAsync(id);
    if (question == null) return NotFound();
    return View(question);
}

[HttpPost]
public async Task<IActionResult> EditQuestion(int id, string text, QuestionType type, bool isRequired)
{
    var question = await _context.Questions.FindAsync(id);
    if (question == null) return NotFound();

    question.Text = text;
    question.Type = type;
    question.IsRequired = isRequired;

    await _context.SaveChangesAsync();
    return RedirectToAction("SurveyDetail", new { id = question.SurveyId });
}
public async Task<IActionResult> Announcements()
{
    var announcements = await _context.Announcements.OrderByDescending(a => a.Date).ToListAsync();
    return View(announcements);
}

[HttpPost]
public async Task<IActionResult> AddAnnouncement(string title, DateTime date)
{
    if (!string.IsNullOrWhiteSpace(title))
    {
        _context.Announcements.Add(new Announcement { Title = title, Date = date });
        await _context.SaveChangesAsync();
    }
    return RedirectToAction("Announcements");
}

[HttpPost]
public async Task<IActionResult> DeleteAnnouncement(int id)
{
    var item = await _context.Announcements.FindAsync(id);
    if (item != null)
    {
        _context.Announcements.Remove(item);
        await _context.SaveChangesAsync();
    }
    return RedirectToAction("Announcements");
}
[HttpPost]
public async Task<IActionResult> MoveQuestionUp(int id, int surveyId)
{
    var question = await _context.Questions.FindAsync(id);
    if (question == null) return NotFound();

    var previous = await _context.Questions
        .Where(q => q.SurveyId == surveyId && q.OrderIndex < question.OrderIndex)
        .OrderByDescending(q => q.OrderIndex)
        .FirstOrDefaultAsync();

    if (previous != null)
    {
        (question.OrderIndex, previous.OrderIndex) = (previous.OrderIndex, question.OrderIndex);
        await _context.SaveChangesAsync();
    }

    return RedirectToAction("SurveyDetail", new { id = surveyId });
}

[HttpPost]
public async Task<IActionResult> MoveQuestionDown(int id, int surveyId)
{
    var question = await _context.Questions.FindAsync(id);
    if (question == null) return NotFound();

    var next = await _context.Questions
        .Where(q => q.SurveyId == surveyId && q.OrderIndex > question.OrderIndex)
        .OrderBy(q => q.OrderIndex)
        .FirstOrDefaultAsync();

    if (next != null)
    {
        (question.OrderIndex, next.OrderIndex) = (next.OrderIndex, question.OrderIndex);
        await _context.SaveChangesAsync();
    }

    return RedirectToAction("SurveyDetail", new { id = surveyId });
}
    }
    

    
}


