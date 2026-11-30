using System;
using System.Collections.Generic;

namespace AllatokMenhely.Models;

public partial class Orokbeadasok
{
    public int Id { get; set; }

    public int AllatId { get; set; }

    public string GazdiNev { get; set; } = null!;

    public string GazdiTelefon { get; set; } = null!;

    public DateOnly Datum { get; set; }

    public virtual Allatok Allat { get; set; } = null!;
}
