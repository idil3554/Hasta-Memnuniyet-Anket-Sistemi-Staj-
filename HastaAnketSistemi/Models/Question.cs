namespace HastaAnketSistemi.Models
{
    public class Question
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public Survey? Survey { get; set; }
        public string Text { get; set; } = string.Empty;
        public QuestionType Type { get; set; }
        public bool IsRequired { get; set; } = true;
        public int OrderIndex { get; set; }

        public List<QuestionOption> Options { get; set; } = new();
    }
}