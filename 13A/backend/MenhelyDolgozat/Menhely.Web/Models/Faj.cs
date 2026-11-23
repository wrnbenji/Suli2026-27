namespace Menhely.Web.Models;

public class Faj
{
    public int Id { get; set; }

    public string Nev { get; set; } = null!;

    // Navigáció: az adott fajhoz tartozó állatok
    public ICollection<Allat> Allatok { get; set; } = new List<Allat>();
}
