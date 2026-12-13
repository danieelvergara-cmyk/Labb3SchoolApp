using System;
using System.Collections.Generic;
using Labb3SchoolApp.Models;
using Microsoft.EntityFrameworkCore;

namespace Labb3SchoolApp.Data;

public partial class SchoolDbContext : DbContext
{
    public SchoolDbContext()
    {
    }

    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost,1433;Database=SchoolDB;User Id=sa;Password=Mssql_Lektion2026;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassId).HasName("PK__Classes__CB1927C04DA6C11E");

            entity.Property(e => e.ClassName).HasMaxLength(10);

            entity.HasOne(d => d.ClassRespons).WithMany(p => p.Classes)
                .HasForeignKey(d => d.ClassResponsId)
                .HasConstraintName("FK__Classes__ClassRe__3B75D760");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__Courses__C92D7187718A1190");

            entity.Property(e => e.CourseId).HasColumnName("CourseID");
            entity.Property(e => e.CourseName).HasMaxLength(20);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F11D9673033");

            entity.Property(e => e.EmployeeRole).HasMaxLength(20);
            entity.Property(e => e.Firstname).HasMaxLength(20);
            entity.Property(e => e.Lastname).HasMaxLength(20);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId).HasName("PK__Grades__54F87A57CDB514AD");

            entity.Property(e => e.Grade1)
                .HasMaxLength(5)
                .HasColumnName("Grade");
            entity.Property(e => e.Review).HasMaxLength(250);

            entity.HasOne(d => d.GradeSetter).WithMany(p => p.Grades)
                .HasForeignKey(d => d.GradeSetterId)
                .HasConstraintName("FK__Grades__GradeSet__4222D4EF");

            entity.HasOne(d => d.InCourse).WithMany(p => p.Grades)
                .HasForeignKey(d => d.InCourseId)
                .HasConstraintName("FK__Grades__InCourse__4316F928");

            entity.HasOne(d => d.Student).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__Grades__StudentI__412EB0B6");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Students__32C52B99F8585BE7");

            entity.Property(e => e.Firstname).HasMaxLength(30);
            entity.Property(e => e.Lastname).HasMaxLength(30);
            entity.Property(e => e.PersonalNumber).HasMaxLength(13);

            entity.HasOne(d => d.Class).WithMany(p => p.Students)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK__Students__ClassI__3E52440B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
