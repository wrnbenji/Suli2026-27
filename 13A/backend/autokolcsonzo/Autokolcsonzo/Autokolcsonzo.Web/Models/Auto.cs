using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Autokolcsonzo.Web.Models;

public class Auto
{
    
    public int Id { get; set; }


    public Guid Guid { get; set; } = new();

    [Display(Name = "Rendszám")]
    [Required(ErrorMessage = "A rendszám megadása kötelező.")]
    [StringLength(10, ErrorMessage = "A rendszám legfeljebb 10 karakter.")]
    public string Rendszam { get; set; } = null!;

    public string Marka { get; set; } = null!;

    
    public string Modell { get; set; } = null!;

    
    public int Evjarat { get; set; }

    
    public string Uzemanyag { get; set; } = null!;

    
    public int NapiDij { get; set; }

  
    public ICollection<Kolcsonzes> Kolcsonzesek { get; set; } = new List<Kolcsonzes>();


}
