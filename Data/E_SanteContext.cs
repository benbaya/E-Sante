using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using E_Sante.Models;

namespace E_Sante.Data
{
    public class E_SanteContext : DbContext
    {
        public E_SanteContext (DbContextOptions<E_SanteContext> options)
            : base(options)
        {
        }

        public DbSet<E_Sante.Models.Patient> Patient { get; set; } = default!;
        public DbSet<E_Sante.Models.Pharmacien> Pharmacien { get; set; } = default!;
        public DbSet<E_Sante.Models.Medicament> Medicament { get; set; } = default!;
        public DbSet<E_Sante.Models.Ordonnance> Ordonnance { get; set; } = default!;
    }
}
