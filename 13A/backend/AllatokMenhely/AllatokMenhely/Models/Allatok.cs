using System;
using System.Collections.Generic;

namespace AllatokMenhely.Models;

public partial class Allatok
{
    public int Id { get; set; }

    public string Nev { get; set; } = null!;

    public int FajId { get; set; }
    public Guid Guid { get; set; } = new();

    public int SzuletesiEv { get; set; }

    public string Nem { get; set; } = null!;

    public string? Leiras { get; set; }

    public string? Kep { get; set; }

    public DateOnly Bekerules { get; set; }

    public bool Orokbeadva { get; set; }

    public virtual Fajok Faj { get; set; } = null!;

    public virtual Orokbeadasok? Orokbeadasok { get; set; }
}
