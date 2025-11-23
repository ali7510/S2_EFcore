using Microsoft.EntityFrameworkCore;
using S2_EFcore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace S2_EFcore.DatabaseContexts
{
    internal class AirlineContext : DbContext
    {
        public AirlineContext() : base()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-O072EL3\\SQLEXPRESS;Database=Airline_Database;Trusted_Connection=true;TrustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Airline_Phones> AirlinesPhones { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Employee_Qualifications> EmployeesQualifications { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Crew> Crewers { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<AircraftRoute> AircraftRoutes { get; set; }

    }
}
