using Menhely.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Menhely.Web.Data;

public class MenhelyContext : DbContext
{
   

    public DbSet<Faj> Fajok { get; set; }
    public DbSet<Allat> Allatok { get; set; }
    public DbSet<Orokbefogadas> Orokbefogadasok { get; set; }

   
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string c = "Server=localhost;Database=menhely;Uid=root;Pwd=root;";
        optionsBuilder.UseMySql(c, ServerVersion.AutoDetect(c));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- fajok ----------
        modelBuilder.Entity<Faj>(entity =>
        {
            entity.ToTable("fajok");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nev).HasColumnName("nev").HasMaxLength(50).IsRequired();
        });

        // ---------- allatok ----------
        modelBuilder.Entity<Allat>(entity =>
        {
            entity.ToTable("allatok");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nev).HasColumnName("nev").HasMaxLength(50).IsRequired();
            entity.Property(e => e.FajId).HasColumnName("faj_id");
            entity.Property(e => e.SzuletesiEv).HasColumnName("szuletesi_ev");
            entity.Property(e => e.Nem).HasColumnName("nem").HasMaxLength(1).IsFixedLength().IsRequired();
            entity.Property(e => e.Leiras).HasColumnName("leiras").HasColumnType("text");
            entity.Property(e => e.Bekerules).HasColumnName("bekerules").HasColumnType("date");
            entity.Property(e => e.Orokbefogadva).HasColumnName("orokbefogadva");

            // Faj 1 : N Allat
            entity.HasOne(e => e.Faj)
                  .WithMany(f => f.Allatok)
                  .HasForeignKey(e => e.FajId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- orokbefogadasok ----------
        modelBuilder.Entity<Orokbefogadas>(entity =>
        {
            entity.ToTable("orokbefogadasok");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AllatId).HasColumnName("allat_id");
            entity.Property(e => e.GazdiNev).HasColumnName("gazdi_nev").HasMaxLength(100).IsRequired();
            entity.Property(e => e.GazdiTelefon).HasColumnName("gazdi_telefon").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Datum).HasColumnName("datum").HasColumnType("date");

            // Allat 1 : 0..1 Orokbefogadas
            entity.HasOne(e => e.Allat)
                  .WithOne(a => a.Orokbefogadas)
                  .HasForeignKey<Orokbefogadas>(e => e.AllatId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
