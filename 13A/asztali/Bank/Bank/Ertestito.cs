using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class Ertestito
    {
        public void PenzLevetele(int egyenleg, int penz)
        {

            Console.WriteLine($"A számládról levettél -{penz} Ft-t, jelenlegi egyenleged : {egyenleg}");

        }
        public void PenzHozzaadas(int egyenleg, int penz)
        {

            Console.WriteLine($"A számládról hozzáadtál +{penz} Ft-t, jelenlegi egyenleged : {egyenleg}");
        }
        public void Hiba()
        {
            Console.WriteLine("nincs eleg pénz a számládon");
        }
    }
}
