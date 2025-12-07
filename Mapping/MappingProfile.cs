using AutoMapper;
using E_Sante.Models;
using E_Sante.Dtos;

namespace E_Sante.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Patient
            CreateMap<Patient, PatientDto>().ReverseMap();

            // Pharmacien
            CreateMap<Pharmacien, PharmacienDto>().ReverseMap();

            // Medicament
            CreateMap<Medicament, MedicamentDto>().ReverseMap();

            // Ordonnance
            CreateMap<Ordonnance, OrdonnanceDto>().ReverseMap();
        }
    }
}
