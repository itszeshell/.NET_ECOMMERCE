using Core.Entities.Concrete;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Concrete.EntityFramework
{
    //Context : Db tabloları ie proje classlarını bağlamak 
    public class NorthwindContext : DbContext // DbContext EntityFrameworkCore nugetınden geldi 
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) //projenin hangi db ile ilşkili olduğunu belirttiğimiz method 
        {
            optionsBuilder.UseSqlServer(@"Server= (localdb)\MSSQLLocalDB;Database = csharp_proje_db; Trusted_Connection=true "); // burada @ kullanmak \\ kullanıyorum bunu normal algıla demek normalde burada "Server=10.0.0.1" gibi bişi olur
        }

        public DbSet<Product> Products { get; set; } //  benim product nesnemi dbdeki products tableına bağla
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; } //EF ye diyoruz ki benim bi order nesnem var bunu dbdeki orders tablosu ile ilişkilendir demek 
        public DbSet<OperationClaim> OperationClaims { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserOperationClaim> UserOperationClaims { get; set; }

    }
}
