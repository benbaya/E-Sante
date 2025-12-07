using E_Sante.Data;
using E_Sante.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace E_Sante.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly E_SanteContext _ctx;

        // Constructeur
        public PatientRepository(E_SanteContext ctx)
        {
            _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
        }

        // Méthodes
        public async Task AddAsync(Patient patient)
        {
            await _ctx.Patient.AddAsync(patient);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Patient patient)
        {
            _ctx.Patient.Update(patient);
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var patient = await _ctx.Patient.FindAsync(id);
            if (patient != null)
            {
                _ctx.Patient.Remove(patient);
                await _ctx.SaveChangesAsync();
            }
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _ctx.Patient.FindAsync(id);
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await _ctx.Patient.ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _ctx.Patient.AnyAsync(p => p.Id == id);
        }
    }
}
