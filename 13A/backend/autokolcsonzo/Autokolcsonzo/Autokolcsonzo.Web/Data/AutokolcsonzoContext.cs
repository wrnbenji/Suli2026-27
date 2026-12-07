using Autokolcsonzo.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Autokolcsonzo.Web.Data;

public class AutokolcsonzoContext : DbContext
{
    public AutokolcsonzoContext(DbContextOptions<AutokolcsonzoContext> options) : base(options)
    {
        //EZ A PROGRAM.CS-ből jön, amit az appsettings.json fájlból szed ki
    }

    public DbSet<Auto> Autok { get; set; }
    public DbSet<Ugyfel> Ugyfelek { get; set; }
    public DbSet<Kolcsonzes> Kolcsonzesek { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- autok ----------
        modelBuilder.Entity<Auto>(entity =>
        {
            entity.ToTable("autok");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Guid).IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Guid).HasColumnName("guid");          // Pomelo: Guid <-> CHAR(36)
            entity.Property(e => e.Rendszam).HasColumnName("rendszam").HasMaxLength(10);
            entity.Property(e => e.Marka).HasColumnName("marka").HasMaxLength(50);
            entity.Property(e => e.Modell).HasColumnName("modell").HasMaxLength(50);
            entity.Property(e => e.Evjarat).HasColumnName("evjarat");
            entity.Property(e => e.Uzemanyag).HasColumnName("uzemanyag").HasMaxLength(20);
            entity.Property(e => e.NapiDij).HasColumnName("napi_dij");
        });

        // ---------- ugyfelek ----------
        modelBuilder.Entity<Ugyfel>(entity =>
        {
            entity.ToTable("ugyfelek");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Guid).IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Guid).HasColumnName("guid");
            entity.Property(e => e.Nev).HasColumnName("nev").HasMaxLength(100);
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(100);
            entity.Property(e => e.Telefon).HasColumnName("telefon").HasMaxLength(20);
            entity.Property(e => e.Varos).HasColumnName("varos").HasMaxLength(50);
            entity.Property(e => e.Regisztracio).HasColumnName("regisztracio").HasColumnType("date");
        });

        // ---------- kolcsonzesek ----------
        modelBuilder.Entity<Kolcsonzes>(entity =>
        {
            entity.ToTable("kolcsonzesek");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Guid).IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Guid).HasColumnName("guid");
            entity.Property(e => e.AutoId).HasColumnName("auto_id");
            entity.Property(e => e.UgyfelId).HasColumnName("ugyfel_id");
            entity.Property(e => e.Kezdet).HasColumnName("kezdet").HasColumnType("date");
            entity.Property(e => e.Napok).HasColumnName("napok");

            entity.HasOne(e => e.Auto)
                  .WithMany(a => a.Kolcsonzesek)
                  .HasForeignKey(e => e.AutoId);

            entity.HasOne(e => e.Ugyfel)
                  .WithMany(u => u.Kolcsonzesek)
                  .HasForeignKey(e => e.UgyfelId);
        });
    }
}
