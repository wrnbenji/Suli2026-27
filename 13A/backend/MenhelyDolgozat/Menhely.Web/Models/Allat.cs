namespace Menhely.Web.Models;

public class Allat
{
    public int Id { get; set; }

    public string Nev { get; set; } = null!;

    public int FajId { get; set; }

    public int SzuletesiEv { get; set; }

    /// <summary>"H" = hím, "N" = nőstény</summary>
    public string Nem { get; set; } = null!;

    public string? Leiras { get; set; }

    public DateTime Bekerules { get; set; }

    public bool Orokbefogadva { get; set; }

    // Navigációs tulajdonságok
    public Faj? Faj { get; set; }

    public Orokbefogadas? Orokbefogadas { get; set; }

    public Allat()
    {
        Orokbefogadva = false;
        Bekerules = DateTime.Now;
    }
}
