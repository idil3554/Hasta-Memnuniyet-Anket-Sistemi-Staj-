namespace HastaAnketSistemi.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Doctor> Doctors { get; set; } = new();
    }
}