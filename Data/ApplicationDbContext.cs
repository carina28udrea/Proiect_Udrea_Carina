using Microsoft.EntityFrameworkCore;
using Proiect_Udrea_Carina.Models;
using System.Collections.Generic;

namespace Proiect_Udrea_Carina.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // tabele
        public DbSet<Proprietate> Proprietati { get; set; }
        public DbSet<Proprietar> Proprietari { get; set; }
        public DbSet<Chirias> Chiriasi { get; set; }
        public DbSet<ContractInchiere> Contracte { get; set; }
        public DbSet<Plata> Plati { get; set; }
    }
}
