using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace JWTTESTAPP.Models;

public partial class AptonlineContext : DbContext
{
    public AptonlineContext()
    {
    }

    public AptonlineContext(DbContextOptions<AptonlineContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aptest> Aptests { get; set; }

    public virtual DbSet<Emptest> Emptests { get; set; }

    public virtual DbSet<Usermaster> Usermasters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=APTONLINE;Integrated Security=True;Encrypt=False;Trust Server Certificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aptest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__APTEST__3214EC27F4CAC893");

            entity.ToTable("APTEST");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Description)
                .HasMaxLength(40)
                .HasColumnName("description");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.Modules)
                .HasMaxLength(40)
                .HasColumnName("modules");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Emptest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EMPTEST__3213E83F831BE381");

            entity.ToTable("EMPTEST");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(40)
                .HasColumnName("description");
            entity.Property(e => e.Duration)
                .HasMaxLength(40)
                .HasColumnName("duration");
            entity.Property(e => e.Modules)
                .HasMaxLength(40)
                .HasColumnName("modules");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Usermaster>(entity =>
        {
            entity.ToTable("Usermaster");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
