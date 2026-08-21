namespace HastaAnketSistemi.Models
{
    public class SurveyResponse
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public Survey? Survey { get; set; }

        // QR hangi doktora aitse, bu yanıt o doktora bağlanır (opsiyonel olabilir)
        public int? DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public List<Answer> Answers { get; set; } = new();
    }
}