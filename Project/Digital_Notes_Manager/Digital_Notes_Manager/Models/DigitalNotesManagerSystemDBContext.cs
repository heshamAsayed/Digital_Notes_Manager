using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Digital_Notes_Manager.Models
{
    internal class DigitalNotesManagerSystemDBContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder.UseSqlServer("Server=DESKTOP-HESHAM\\SQLEXPRESS;Database=DigitalNotesManagerSystemDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False");
       
    }
}
