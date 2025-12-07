using System;
using System.Collections.Generic;

namespace E_Sante.Dtos
{
    public class OrdonnanceDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int PharmacienId { get; set; }
        public required DateTime Date { get; set; }
        public List<MedicamentDto> Medicaments { get; set; } = new();
    }
}
