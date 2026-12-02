using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Xml.Serialization;

namespace ParkolohazDolgozat
{
    public class Parkolohaz
    {
        
        public Parkolohaz(int kapacitas, List<string> engedelyezett)
        {
            Kapacitas = kapacitas;
            EngedelyezettAutok = engedelyezett;
            BentAlloAutok = new List<string>();
        }
        public int Kapacitas { get; set; }
        public List<string> EngedelyezettAutok { get; set; }
        public List<string> BentAlloAutok { get; set; }
        public int Bevetel { get; set; } = 0;
        public Random Random { get; set; } = new Random();


        public event Autokezelo Behajtott;
        public event Autokezelo NemEngedelyezett;
        public event Autokezelo MarBentVan;
        public event Ertesites Elutasitva;
        public event Ertesites Megtelt;
        public event KihajtasKezelo Kihajtott;
        public event Ertesites HelyFelszabadult;
        public event Autokezelo NincsBent;



        public void Behajt(string rendszam)
        {
            if (EngedelyezettAutok.Contains(rendszam) && BentAlloAutok.Count < Kapacitas)
            {
                BentAlloAutok.Add(rendszam);
                Behajtott?.Invoke(rendszam);
                if (BentAlloAutok.Count == Kapacitas)
                {
                    Megtelt?.Invoke();
                }

            }
            if(BentAlloAutok.Count == Kapacitas)
            {
                Elutasitva?.Invoke();
            }
           
            if (!EngedelyezettAutok.Contains(rendszam))
                {

                NemEngedelyezett?.Invoke(rendszam);
            }

        }
        public void Kihajt(string rendszam )
        {
            if (BentAlloAutok.Contains(rendszam))
            {
                BentAlloAutok.Remove(rendszam);
                int dij = Dij();
                Bevetel += dij;
                Kihajtott?.Invoke(rendszam, int.Parse(Random.ToString()), dij);
                HelyFelszabadult?.Invoke();

                
                
                
            }
            else
            {
                NincsBent?.Invoke(rendszam);
                
            }
        }

        private int Dij() {
        
        return Random.Next(5, 15)*10;
        }
       



    }
}
