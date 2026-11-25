using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raktarkezeolo
{
    public class Kijelzo
    {
        public  void Feliratkozik(Raktar raktar)
        {
            raktar.Bevetelezve += Bevetel;
            raktar.Kiadva += Kiadas;
            raktar.KeszletHiany += Hiany;
            raktar.MinimumAlatt += Minimum;
            raktar.IsmeretlenTermek += Ismeretlen;
        }
        private void Kiir(string szoveg, ConsoleColor szin)
        {
            
            Console.ForegroundColor = szin;
            Console.WriteLine(szoveg);
            Console.ForegroundColor = ConsoleColor.White;

        }
        private void Bevetel(string termek, int mennyiseg, int keszlet)
        {
            Kiir($"[BEVÉT] {termek}: +{mennyiseg} db, készlet: {keszlet} db", ConsoleColor.Green);
        }
        private void Kiadas(string termek, int mennyiseg, int keszlet)
        {
            Kiir($"[KIADÁS] csavar: -20 db, készlet: 30 db", ConsoleColor.Green);
        }
        private void Hiany(string termek, int mennyiseg, int keszlet)
        {
            Kiir($"[HIÁNY] csavar: nincs 40 db (készlet: 30 db)", ConsoleColor.Green);
        }
        private void Minimum(string termek, int mennyiseg, int keszlet)
        {
            Kiir($"[MINIMUM] anya: csak 15 db maradt", ConsoleColor.Green);
        }
        private void Ismeretlen(string termek, int mennyiseg, int keszlet)
        {
            Kiir($"[ISMERETLEN] Nincs ilyen termék:kalapács", ConsoleColor.Green);
        }


    }
}
