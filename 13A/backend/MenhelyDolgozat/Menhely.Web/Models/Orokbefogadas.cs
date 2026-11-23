using System.ComponentModel.DataAnnotations;

namespace Menhely.Web.Models;

public class Orokbefogadas
{
    public int Id { get; set; }

    public int AllatId { get; set; }

    [Display(Name = "Gazdi neve")]
    [Required(ErrorMessage = "A gazdi nevének megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A név legfeljebb 100 karakter lehet.")]
    public string GazdiNev { get; set; } = null!;

    [Display(Name = "Telefonszám")]
    [Required(ErrorMessage = "A telefonszám megadása kötelező.")]
    [StringLength(20, ErrorMessage = "A telefonszám legfeljebb 20 karakter lehet.")]
    [Phone(ErrorMessage = "Érvénytelen telefonszám.")]
    public string GazdiTelefon { get; set; } = null!;

    [Display(Name = "Örökbefogadás dátuma")]
    [DataType(DataType.Date)]
    public DateTime Datum { get; set; }

    // Navigáció
    public Allat? Allat { get; set; }
}
