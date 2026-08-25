using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HastaAnketSistemi.Data;
using HastaAnketSistemi.Models;

namespace HastaAnketSistemi.Controllers
{
    public class AnketController : Controller
    {
        private readonly AppDbContext _context;

        public AnketController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Doldur()
        {
            var survey = await _context.Surveys
                .Include(s => s.Questions)
                .FirstOrDefaultAsync(s => s.IsActive);

            if (survey == null)
            {
                return Content("Şu anda aktif bir anket bulunmuyor.");
            }

            ViewBag.Doctors = await _context.Doctors.Include(d => d.Department).ToListAsync();
            return View(survey);
        }

        [HttpPost]
        public async Task<IActionResult> Doldur(int surveyId, int doctorId, Dictionary<int, string> answers)
        {
            var response = new SurveyResponse
            {
                SurveyId = surveyId,
                DoctorId = doctorId,
                SubmittedAt = DateTime.Now
            };
            _context.SurveyResponses.Add(response);
            await _context.SaveChangesAsync();

            foreach (var kvp in answers)
            {
                int questionId = kvp.Key;
                string value = kvp.Value;

                var question = await _context.Questions.FindAsync(questionId);
                if (question == null) continue;

                var answer = new Answer
                {
                    SurveyResponseId = response.Id,
                    QuestionId = questionId
                };

                if (question.Type == QuestionType.Rating && int.TryParse(value, out int ratingVal))
                {
                    answer.RatingValue = ratingVal;
                }
                else
                {
                    answer.TextValue = value;
                }

                _context.Answers.Add(answer);
            }

            await _context.SaveChangesAsync();

            return View("Tesekkur");
        }
    }
}