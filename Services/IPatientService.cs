using E_Sante.Models;

namespace E_Sante.Services
{
    public interface IPatientService
    {
        Task AddAsync(Patient patient);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Patient>> GetAllAsync();
        Task<Patient?> GetByIdAsync(int id);
        Task UpdateAsync(Patient patient);
    }
}