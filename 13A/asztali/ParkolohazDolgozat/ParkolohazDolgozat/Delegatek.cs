using System;
using System.Collections.Generic;
using System.Text;

namespace ParkolohazDolgozat
{
    public delegate void Autokezelo(string rendszam);
    public delegate void KihajtasKezelo(string rendszam, int perc, int dij);
    public delegate void Ertesites();
}
