using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_1
{
    internal class ApplicationDbContext : DbContext
    {
        //protected ApplicationDbContext() :base()
        //{
        //}
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=ReadMoreBooksDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
         
            // base.OnConfiguring(optionsBuilder);

            public DbSet<book> books { get; set; }
            public DbSet<author> authors { get; set; }
            public DbSet<Category> Category {  get; set; }


        }
    }
