namespace E_Sante.Dtos
{
    public class PharmacienDto
    {
        public int Id { get; set; }
        public required string Nom { get; set; }
        public required string Email { get; set; }
        public required string Telephone { get; set; }
    }
}
