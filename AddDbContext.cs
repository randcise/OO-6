using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP6.DB
{
    public class AddDbContext : DbContext 
    {
        public DbSet<Patient> Patients { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=medicaldatabase.db");
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<Patient>().HasData(
                new Patient { PatientId = 1, PatientName = "Наталія", Surname = "Мельник", Year = 2000, Diagnosis = "Залізодефіцитна анемія", Treatment = "Препарати заліза Феррум Лек, вітамін С, дієта багата залізом" });
        }
    }
}
