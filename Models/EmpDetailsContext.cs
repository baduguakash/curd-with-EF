using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EmpEfCurd.Models;

public partial class EmpDetailsContext : DbContext
{
    public EmpDetailsContext()
    {
    }

    public EmpDetailsContext(DbContextOptions<EmpDetailsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Common> Commons { get; set; }

    public virtual DbSet<Common1> Common1s { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Employeeinfo> Employeeinfos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Common>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("common");

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Common1>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("common1");

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Empid);

            entity.ToTable("Employee");

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmpName)
                .HasMaxLength(25)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Employeeinfo>(entity =>
        {
            entity.HasKey(e => e.Empid);

            entity.ToTable("Employeeinfo");

            entity.Property(e => e.Empid).ValueGeneratedNever();
            entity.Property(e => e.Adress)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Designation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Qualification)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.State)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
