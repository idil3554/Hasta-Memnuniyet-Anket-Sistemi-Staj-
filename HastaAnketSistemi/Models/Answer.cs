namespace HastaAnketSistemi.Models
{
    public class Answer
    {
        public int Id { get; set; }
        public int SurveyResponseId { get; set; }
        public SurveyResponse? SurveyResponse { get; set; }

        public int QuestionId { get; set; }
        public Question? Question { get; set; }

        // Puanlama sorusu ise buraya 1-10 arası değer yazılır
        public int? RatingValue { get; set; }

        // Metin cevabı veya çoktan seçmeli cevap buraya yazılır
        public string? TextValue { get; set; }
    }
}