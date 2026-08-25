namespace HastaAnketSistemi.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public string IdentityUserId { get; set; } = string.Empty;
        public string? InitialPassword { get; set; } // Sadece admin panelinde gösterim amaçlı
    }
}