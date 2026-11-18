using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class Szamla
    {
        public event TranzakcioKezelo Befizetve;
        public event TranzakcioKezelo Kifizetve;
        public event SzovegKezelo FedezetHiany;





        public int egyenleg {  get; set; }
        public int alacsonylimit { get; set; }




        public Szamla(int e, int limit = 10000)
        {
            egyenleg = e;
            alacsonylimit = limit;
        }

        public void PenzHozzadasa(int penz )
        {
            egyenleg += penz;
            Befizetve?.Invoke(penz , egyenleg);
        }
        public void PenzLevetele(int penz)
        {
            if (penz > egyenleg) {
                FedezetHiany?.Invoke("");

            }
            egyenleg -= penz;
            Kifizetve?.Invoke(penz, egyenleg);
        }

    }
}
