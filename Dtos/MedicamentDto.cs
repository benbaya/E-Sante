namespace E_Sante.Dtos
{
    public class MedicamentDto
    {
        public int Id { get; set; }
        public required string Nom { get; set; }
        public required string Description { get; set; }
        public required string Dosage { get; set; }
        public required decimal Prix { get; set; }
    }
}
