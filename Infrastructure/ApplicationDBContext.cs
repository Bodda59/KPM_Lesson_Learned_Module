using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Domains.Entities;
using System.Security.Cryptography;
using Domain.Entities;

namespace Infrastructure
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }
        public DbSet<Industry> Industry { get; set; }
        public DbSet<Department> Department { get; set; }
        public DbSet<Function> Function { get; set; }
        public DbSet<DepartmentFunction> DepartmentFunction { get; set; }
        public DbSet<Lesson> Lesson { get; set; }
        public DbSet<ApplicationUser> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDBContext).Assembly);
        }
        

    }
}
