using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace InfraStructure.Configurations
{
    public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
    {
        public void Configure(EntityTypeBuilder<Lesson> builder)
        {
            builder.HasKey(l => l.Id);

            builder.Property(l => l.Title).IsRequired().HasMaxLength(300);
            builder.Property(l => l.ProjectName).IsRequired().HasMaxLength(300);
            builder.Property(l => l.ValueProposition).HasMaxLength(1000);
            builder.Property(l => l.Description).HasColumnType("text");

            builder.HasOne(l => l.Department)
                .WithMany(d => d.lessons)
                .HasForeignKey(l => l.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(l => l.Function)
                .WithMany(f => f.lessons)
                .HasForeignKey(l => l.FunctionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(l => l.Industry)
                .WithMany(i => i.lessons)
                .HasForeignKey(l => l.industryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}