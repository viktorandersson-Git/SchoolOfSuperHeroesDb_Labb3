using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using static SchoolOfSuperHeroesDb_Labb3.Staffs;

namespace SchoolOfSuperHeroesDb_Labb3.Models;

public partial class SchoolOfSuperHeroesContext : DbContext
{
    public SchoolOfSuperHeroesContext()
    {
    }

    public SchoolOfSuperHeroesContext(DbContextOptions<SchoolOfSuperHeroesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentList> StudentLists { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<View_GradesFromLastMonth> View_Grades_From_Last_Month { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server = .; Database = SchoolOfSuperHeroes; Integrated Security = true; Trust Server Certificate = true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Class__3214EC07BF5A1EC1");

            entity.ToTable("Class");

            entity.Property(e => e.ClassName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.MentorNavigation).WithMany(p => p.Classes)
                .HasForeignKey(d => d.Mentor)
                .HasConstraintName("FK__Class__Mentor__4F7CD00D");
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GRADE__3214EC27B483ADFD");

            entity.ToTable("GRADE");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Score)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Staff).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StaffId)
                .HasConstraintName("FK__GRADE__StaffId__5BE2A6F2");

            entity.HasOne(d => d.StudentList).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StudentListId)
                .HasConstraintName("FK__GRADE__StudentLi__5CD6CB2B");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ROLES__3214EC07C73A46BD");

            entity.ToTable("ROLES");

            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Staff__3214EC07B7C8E58A");

            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Role).WithMany(p => p.Staff)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__Staff__RoleId__4CA06362");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Student__3214EC07EDDF9F1E");

            entity.ToTable("Student");

            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Scnumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SCNumber");

            entity.HasOne(d => d.Class).WithMany(p => p.Students)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK__Student__ClassId__52593CB8");
        });

        modelBuilder.Entity<StudentList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StudentL__3214EC07E6180E55");

            entity.ToTable("StudentList");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentLists)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_StudentList_StudentId");

            entity.HasOne(d => d.Subject).WithMany(p => p.StudentLists)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK_StudentList_SubjectId");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Subjects__3214EC27F254F3D3");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Staff).WithMany(p => p.Subjects)
                .HasForeignKey(d => d.StaffId)
                .HasConstraintName("FK__Subjects__StaffI__5535A963");
        });

        modelBuilder.Entity<View_GradesFromLastMonth>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("GradesFromLastMonth");
        });
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    
}
