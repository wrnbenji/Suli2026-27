using System;
using System.Collections.Generic;
using System.Text;

namespace ParkolohazDolgozat
{
    internal class Naplo
    {
        List<string> naplo = new List<string>();

        public event Autokezelo behajtjegyzes;
        public event KihajtasKezelo kihajtjegyzes;
        public void Feliratkozik(Parkolohaz parkolohaz)
        {

             parkolohaz.Behajtott += behajtjegyzes;
            parkolohaz.Kihajtott += kihajtjegyzes;
           
        }
        
        

        public void Kiir()
        {
            Console.WriteLine("---Napló----");
            foreach(string i in naplo)
            {
                Console.WriteLine(i);
            }

        }
    }
}
