using System;
using System.Collections.Generic;

namespace AllatokMenhely.Models;

public partial class Fajok
{
    public int Id { get; set; }

    public string Nev { get; set; } = null!;

    public virtual ICollection<Allatok> Allatoks { get; set; } = new List<Allatok>();
}
