using Domains.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Configurations
{
    public class departmentFunctionConfiguration : IEntityTypeConfiguration<DepartmentFunction>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<DepartmentFunction> builder)
        {
            builder.HasKey(x => new { x.FunctionId, x.DepartmentId });

            builder.HasOne(x => x.Function)
                .WithMany(f => f.DepartmentFunctions)
                .HasForeignKey(x => x.FunctionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Department)
                .WithMany(d => d.DepartmentFunctions)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}