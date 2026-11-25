using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raktarkezeolo
{
    public delegate void KeszletKezelo(string termek, int mennyiseg, int keszlet);
    public class Raktar
    {
        public event KeszletKezelo Bevetelezve;
        public event KeszletKezelo Kiadva;
        public event KeszletKezelo KeszletHiany;
        public event KeszletKezelo MinimumAlatt;
        public event KeszletKezelo IsmeretlenTermek;
        public Dictionary<string, int> Keszlet { get; set; }
        public int Minimum { get; set; } 

        public Raktar( int min)
        {
            Minimum = min;
            Keszlet["csavar"] = 50;
            Keszlet["anya"] = 30;
            Keszlet["alátét"] = 15;
        }


       
         

        public void Bevetelez(string termek, int mennyiseg)
        {
            if (!Keszlet.ContainsKey(termek))
            {
                Keszlet[termek] = 0;
                IsmeretlenTermek?.Invoke(termek, mennyiseg, Keszlet[termek]);
                return;
            }
            Keszlet[termek] += mennyiseg;
            Bevetelezve?.Invoke(termek, mennyiseg, Keszlet[termek]);

        }

        public void Kiad(string termek, int mennyiseg)
        {
            if (Keszlet.ContainsKey(termek) && Keszlet[termek] >= mennyiseg)
            {
                Keszlet[termek] -= mennyiseg;
            }
            else {

                KeszletHiany?.Invoke(termek, mennyiseg, Keszlet[termek]);
            }
            
        }

        

    }
}
