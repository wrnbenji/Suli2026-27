using System.ComponentModel.DataAnnotations;

namespace Autokolcsonzo.Web.Models;

public class Ugyfel
{
    public Ugyfel()
    {
        Regisztracio = DateTime.Now;
    }

    public int Id { get; set; }

    
    public Guid Guid { get; set; }

    [Display(Name = "Név")]
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(100)]
    public string Nev { get; set; } = null!;

    
    public string Email { get; set; } = null!;

   
    public string Telefon { get; set; } = null!;

    
    public string Varos { get; set; } = null!;

   
    public DateTime Regisztracio { get; set; }

    
    public ICollection<Kolcsonzes> Kolcsonzesek { get; set; } = new List<Kolcsonzes>();
}
