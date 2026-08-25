namespace HastaAnketSistemi.Models
{
    public class DoctorViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? InitialPassword { get; set; }
    }
}