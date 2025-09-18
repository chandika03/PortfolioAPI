using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace portfolioAPI.Models;

public class PortfolioContext : DbContext
{
    public PortfolioContext()
    {
    }

    public PortfolioContext(DbContextOptions<PortfolioContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Certificate> Certificate { get; set; }

    public virtual DbSet<Education> Education { get; set; }

    public virtual DbSet<Profile> Profile { get; set; }

    public virtual DbSet<Project> Project { get; set; }

    public virtual DbSet<Reference> Reference { get; set; }

    public virtual DbSet<Skill> Skill { get; set; }

    public virtual DbSet<WorkExperience> WorkExperience { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    //protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{
    //    modelBuilder.Entity<Certificate>(entity =>
    //    {
    //        entity.HasKey(e => e.CertificateId).HasName("Certificate_PK");

    //        entity.ToTable("Certificate ");

    //        entity.Property(e => e.CertificateId).ValueGeneratedNever();
    //        entity.Property(e => e.CertificateLink)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CertificateName)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);

    //        entity.HasOne(d => d.Profile).WithMany(p => p.Certificates)
    //            .HasForeignKey(d => d.ProfileId)
    //            .OnDelete(DeleteBehavior.ClientSetNull)
    //            .HasConstraintName("Certificate _Profile_FK");
    //    });

    //    modelBuilder.Entity<Education>(entity =>
    //    {
    //        entity.HasKey(e => e.EducationId).HasName("Education_PK");

    //        entity.ToTable("Education");

    //        entity.Property(e => e.EducationId).ValueGeneratedNever();
    //        entity.Property(e => e.Degree)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.InstututionName)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);

    //        entity.HasOne(d => d.Profile).WithMany(p => p.Educations)
    //            .HasForeignKey(d => d.ProfileId)
    //            .OnDelete(DeleteBehavior.ClientSetNull)
    //            .HasConstraintName("Education_Profile_FK");
    //    });

    //    modelBuilder.Entity<Profile>(entity =>
    //    {
    //        entity.HasKey(e => e.ProfileId).HasName("Profile_PK");

    //        entity.ToTable("Profile");

    //        entity.Property(e => e.ProfileId).ValueGeneratedNever();
    //        entity.Property(e => e.Address)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysutcdatetime())");
    //        entity.Property(e => e.Dob).HasColumnName("DOB");
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.GithubLink)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.LinkedInLink)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProfileContactNumber)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProfileName)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.RowStamp).HasDefaultValueSql("(newid())");
    //        entity.Property(e => e.Title)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //    });

    //    modelBuilder.Entity<Project>(entity =>
    //    {
    //        entity.HasKey(e => e.ProjectId).HasName("Projects_PK");

    //        entity.ToTable("Project");

    //        entity.Property(e => e.ProjectId).ValueGeneratedNever();
    //        entity.Property(e => e.GithubLink)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProjectDescription)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ProjectName)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);

    //        entity.HasOne(d => d.Profile).WithMany(p => p.Projects)
    //            .HasForeignKey(d => d.ProfileId)
    //            .OnDelete(DeleteBehavior.ClientSetNull)
    //            .HasConstraintName("Projects_Profile_FK");
    //    });

    //    modelBuilder.Entity<Reference>(entity =>
    //    {
    //        entity.HasKey(e => e.ReferenceId).HasName("References_PK");

    //        entity.ToTable("Reference");

    //        entity.Property(e => e.ReferenceId).ValueGeneratedNever();
    //        entity.Property(e => e.ContactNumber)
    //            .HasMaxLength(20)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Email)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Position)
    //            .HasMaxLength(50)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ReferenceDescription)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.ReferenceName)
    //            .HasMaxLength(1)
    //            .IsUnicode(false);

    //        entity.HasOne(d => d.Profile).WithMany(p => p.References)
    //            .HasForeignKey(d => d.ProfileId)
    //            .OnDelete(DeleteBehavior.ClientSetNull)
    //            .HasConstraintName("References_Profile_FK");
    //    });

    //    modelBuilder.Entity<Skill>(entity =>
    //    {
    //        entity.HasKey(e => e.SkillId).HasName("Skills_PK");

    //        entity.ToTable("Skill");

    //        entity.Property(e => e.SkillId).ValueGeneratedNever();
    //        entity.Property(e => e.SkillDescription)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.SkillName)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);

    //        entity.HasOne(d => d.Profile).WithMany(p => p.Skills)
    //            .HasForeignKey(d => d.ProfileId)
    //            .OnDelete(DeleteBehavior.ClientSetNull)
    //            .HasConstraintName("Skills_Profile_FK");
    //    });

    //    modelBuilder.Entity<WorkExperience>(entity =>
    //    {
    //        entity.HasKey(e => e.WorkExperienceId).HasName("WorkExperience_PK");

    //        entity.ToTable("WorkExperience");

    //        entity.Property(e => e.WorkExperienceId).ValueGeneratedNever();
    //        entity.Property(e => e.Address)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.CompanyName)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);
    //        entity.Property(e => e.Role)
    //            .HasMaxLength(255)
    //            .IsUnicode(false);

    //        entity.HasOne(d => d.Profile).WithMany(p => p.WorkExperiences)
    //            .HasForeignKey(d => d.ProfileId)
    //            .OnDelete(DeleteBehavior.ClientSetNull)
    //            .HasConstraintName("WorkExperience_Profile_FK");
    //    });
    //    modelBuilder.HasSequence("SdssId_Generator").StartsAt(937L);

    //    OnModelCreatingPartial(modelBuilder);
    //}

    //partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
