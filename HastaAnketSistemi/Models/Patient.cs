namespace HastaAnketSistemi.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string IdentityUserId { get; set; } = string.Empty; // Bu hastanın giriş hesabına bağlantısı
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}