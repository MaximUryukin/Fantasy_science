using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Fantasy_science.Models;

public partial class FantasyScienceContext : DbContext
{
    public FantasyScienceContext()
    {
    }

    public FantasyScienceContext(DbContextOptions<FantasyScienceContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Auditorium> Auditoria { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<Office> Offices { get; set; }

    public virtual DbSet<Post> Posts { get; set; }

    public virtual DbSet<Worker> Workers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-42GU4TH4\\SQLEXPRESS;Database=Fantasy_science;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auditorium>(entity =>
        {
            entity.HasKey(e => e.IdAuditorium);

            entity.ToTable("Auditorium");

            entity.Property(e => e.IdAuditorium)
                .ValueGeneratedNever()
                .HasColumnName("ID_Auditorium");
            entity.Property(e => e.AuditoriumName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Auditorium_Name");
            entity.Property(e => e.Floor)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IdOffice).HasColumnName("ID_Office");

            entity.HasOne(d => d.IdOfficeNavigation).WithMany(p => p.Auditoria)
                .HasForeignKey(d => d.IdOffice)
                .HasConstraintName("FK_Office_Auditorium");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.IdEquipment);

            entity.Property(e => e.IdEquipment)
                .ValueGeneratedNever()
                .HasColumnName("ID_Equipment");
            entity.Property(e => e.BalanceDate).HasColumnName("Balance_Date");
            entity.Property(e => e.Descriptoin)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.IdAuditorium).HasColumnName("ID_Auditorium");
            entity.Property(e => e.IdWorker).HasColumnName("ID_Worker");
            entity.Property(e => e.InventoryNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Inventory_Number");
            entity.Property(e => e.NameEquipment)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Name_Equipment");
            entity.Property(e => e.Photo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ServiceLife).HasColumnName("Service_Life");

            entity.HasOne(d => d.IdAuditoriumNavigation).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.IdAuditorium)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Equipment_Auditorium");

            entity.HasOne(d => d.IdWorkerNavigation).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.IdWorker)
                .HasConstraintName("FK_Equipment_Worker");
        });

        modelBuilder.Entity<Office>(entity =>
        {
            entity.HasKey(e => e.IdOffice);

            entity.ToTable("Office");

            entity.Property(e => e.IdOffice)
                .ValueGeneratedNever()
                .HasColumnName("ID_Office");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Full_Name");
            entity.Property(e => e.IdWorkerChief).HasColumnName("ID_Worker_Chief");
            entity.Property(e => e.ShortName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Short_Name");

            entity.HasOne(d => d.IdWorkerChiefNavigation).WithMany(p => p.Offices)
                .HasForeignKey(d => d.IdWorkerChief)
                .HasConstraintName("FK_Office_Worker1");
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(e => e.IdPost);

            entity.ToTable("Post");

            entity.Property(e => e.IdPost)
                .ValueGeneratedNever()
                .HasColumnName("ID_Post");
            entity.Property(e => e.PostName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Post_Name");
            entity.Property(e => e.Salary).HasColumnType("money");
        });

        modelBuilder.Entity<Worker>(entity =>
        {
            entity.HasKey(e => e.IdWorker);

            entity.ToTable("Worker");

            entity.Property(e => e.IdWorker)
                .ValueGeneratedNever()
                .HasColumnName("ID_Worker");
            entity.Property(e => e.BirthYear).HasColumnName("Birth_Year");
            entity.Property(e => e.IdOffice).HasColumnName("ID_Office");
            entity.Property(e => e.IdPost).HasColumnName("ID_Post");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Patronymic)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Surname)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdOfficeNavigation).WithMany(p => p.Workers)
                .HasForeignKey(d => d.IdOffice)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Office_Worker");

            entity.HasOne(d => d.IdPostNavigation).WithMany(p => p.Workers)
                .HasForeignKey(d => d.IdPost)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Post_Worker");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
