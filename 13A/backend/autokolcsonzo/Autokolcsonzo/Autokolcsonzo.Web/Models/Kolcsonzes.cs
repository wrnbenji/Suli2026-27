namespace Autokolcsonzo.Web.Models;

/// <summary>A későbbi feladatokhoz – a kiinduló kód még nem használja.</summary>
public class Kolcsonzes
{
    public int Id { get; set; }
    public Guid Guid { get; set; }

    public int AutoId { get; set; }
    public int UgyfelId { get; set; }

    public DateTime Kezdet { get; set; }
    public int Napok { get; set; }

    
    // Navigációhoz, 

    public Auto? Auto { get; set; }
    public Ugyfel? Ugyfel { get; set; }
}
