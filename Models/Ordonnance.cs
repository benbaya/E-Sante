namespace E_Sante.Models
{
    public class Ordonnance
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public required Patient Patient { get; set; }
        public int PharmacienId { get; set; }
        public required Pharmacien Pharmacien { get; set; }
        public DateTime Date { get; set; }
        public List<Medicament> Medicaments { get; set; } = new();


    }
}
