using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class Bemenet
    {
        //TODO(2. feladat) : a három esemény deklarálása
        public event OsszegKezelo BefizetesKert;
        public event OsszegKezelo KivetKert;
        public event SzovegKezelo HibasBemenet;

        
        
        
        

        // Visszatérési érték: false, ha a felhasználó kilépett
        public bool Feldolgoz(string sor)
        {
            if (sor == "q") return false;
            //if (sor[0] != '-' || sor[0] != '+' || int.TryParse(sor, out _))
            //{
            //    // TODO: HibasBemenet esemény kiváltása (a beírt sorral)
            //    HibasBemenet?.Invoke("Hibás bemenet!!");
            //    return true;
            //}
            if (sor[0] == '+')
            {
                // TODO: BefizetesKert esemény kiváltása (az összeggel)
                BefizetesKert?.Invoke(int.Parse(sor.Substring(1)));
            }
            else
            {
                // TODO: KivetKert esemény kiváltása (az összeggel)
                KivetKert?.Invoke(int.Parse(sor.Substring(1)));
            }
            return true;
        }
    }
}
