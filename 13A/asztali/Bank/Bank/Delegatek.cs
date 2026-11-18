using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{


    // TODO: OsszegKezelo – void, paraméter: int osszeg
    // TODO: TranzakcioKezelo – void, paraméterek: int osszeg, int egyenleg
    // TODO: SzovegKezelo – void, paraméter: string szoveg
    public delegate void OsszegKezelo(int osszeg);
    public delegate void TranzakcioKezelo(int osszeg, int egyenleg);
    public delegate void SzovegKezelo(string szoveg);





}
