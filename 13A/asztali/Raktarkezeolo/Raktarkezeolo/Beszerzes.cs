using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raktarkezeolo
{
    public delegate void RendelesKezelo(string termek, int mennyiseg);
    internal class Beszerzes
    {
        public event RendelesKezelo RendelesKeszult;

        public int celKeszlet { get; set; }
        public Dictionary<string, int> nyitottRendelesek { get; set; }


    }
}
