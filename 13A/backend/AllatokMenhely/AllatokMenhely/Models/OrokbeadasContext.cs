using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace AllatokMenhely.Models;

public partial class OrokbeadasContext : DbContext
{
    public OrokbeadasContext()
    {
    }

    public OrokbeadasContext(DbContextOptions<OrokbeadasContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string c = "Server=localhost;Database=orokbefogadas;Uid=root;Pwd=root;";
            optionsBuilder.UseMySql(c, ServerVersion.AutoDetect(c));
        }
    }

    public virtual DbSet<Allatok> Allatoks { get; set; }

    public virtual DbSet<Fajok> Fajoks { get; set; }

    public virtual DbSet<Orokbeadasok> Orokbeadasoks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_hungarian_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Allatok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("allatok");

            entity.HasIndex(e => e.FajId, "ix_allatok_faj_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Bekerules).HasColumnName("bekerules");
            entity.Property(e => e.FajId).HasColumnName("faj_id");
            entity.Property(e => e.Kep)
                .HasMaxLength(255)
                .HasColumnName("kep");
            entity.Property(e => e.Leiras)
                .HasColumnType("text")
                .HasColumnName("leiras");
            entity.Property(e => e.Nem)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasColumnName("nem");
            entity.Property(e => e.Nev)
                .HasMaxLength(50)
                .HasColumnName("nev");
            entity.Property(e => e.Orokbeadva).HasColumnName("orokbeadva");
            entity.Property(e => e.SzuletesiEv).HasColumnName("szuletesi_ev");

            entity.HasOne(d => d.Faj).WithMany(p => p.Allatoks)
                .HasForeignKey(d => d.FajId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_allatok_fajok");
        });

        modelBuilder.Entity<Fajok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("fajok");

            entity.HasIndex(e => e.Nev, "uq_fajok_nev").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nev)
                .HasMaxLength(50)
                .HasColumnName("nev");
        });

        modelBuilder.Entity<Orokbeadasok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("orokbeadasok");

            entity.HasIndex(e => e.AllatId, "uq_orokbeadasok_allat_id").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AllatId).HasColumnName("allat_id");
            entity.Property(e => e.Datum).HasColumnName("datum");
            entity.Property(e => e.GazdiNev)
                .HasMaxLength(100)
                .HasColumnName("gazdi_nev");
            entity.Property(e => e.GazdiTelefon)
                .HasMaxLength(20)
                .HasColumnName("gazdi_telefon");

            entity.HasOne(d => d.Allat).WithOne(p => p.Orokbeadasok)
                .HasForeignKey<Orokbeadasok>(d => d.AllatId)
                .HasConstraintName("fk_orokbeadasok_allatok");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
