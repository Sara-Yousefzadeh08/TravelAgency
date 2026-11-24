using System.Configuration;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using TravelAgency.Model;

namespace TravelAgency.Data
{
    public class TravelContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConfigurationManager.AppSettings["ConnectionString"]);
        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Agency> Agencies { get; set; }
        public DbSet<AirLine> AirLines { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<SalesMan> SalePersons => Set<SalesMan>();
    }
}