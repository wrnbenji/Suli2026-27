using System;
using System.Collections.Generic;
using System.Text;

namespace ParkolohazDolgozat
{
    public class Sorompo
    {
        public bool Nyitva { get; set; } = true;

        public event Ertesites Lezart, Kinyitott;

        public void Feliratkozik(Parkolohaz parkolohaz)
        {
            parkolohaz.Megtelt += Lezart;
            parkolohaz.HelyFelszabadult += Kinyitott;
        }


        public void Lezar()
        {
            Nyitva = false;
            Lezart?.Invoke();
        }
        public void Kinyit()
        {
            Nyitva = true;
            Kinyitott?.Invoke();
        }



    }
}
