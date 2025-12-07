public class PatientDto
{
    public int Id { get; set; }

    public required string Nom { get; set; }
    public required string Prenom { get; set; }
    public required DateTime DateNaissance { get; set; }
    public required string Sexe { get; set; }
    public required string Telephone { get; set; }
    public required string Adresse { get; set; }
}
