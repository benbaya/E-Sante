namespace E_Sante.Models
{
    public class Pharmacien
    {
        public int Id { get; set; }
        public required string Nom { get; set; }
        public required string Email { get; set; }
        public required string Telephone { get; set; }
        public required byte[] PasswordHash { get; set; }
        public required byte[] PasswordSalt { get; set; }
        public List<Ordonnance> Ordonnances { get; set; } = new();
    }
}
