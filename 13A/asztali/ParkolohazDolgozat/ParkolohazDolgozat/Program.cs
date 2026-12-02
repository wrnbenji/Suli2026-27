using System.Net.WebSockets;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace ParkolohazDolgozat
{
    internal class Program
    {
        static List<string> engedelyezett = new List<string>
            {
            "ABC-123", "KTZ-450", "MNO-777", "RRP-301", "SZH-208", "LKJ-915"
            };
        static Parkolohaz parkolohaz = new Parkolohaz(20, engedelyezett);
       static Sorompo sorompo = new Sorompo();
        
           static Naplo naplo = new Naplo();


        
        static void Main(string[] args)
        {

            sorompo.Feliratkozik(parkolohaz);

            naplo.Feliratkozik(parkolohaz);
            bool fut = true;

            parkolohaz.Megtelt += Parkolohaz_Megtelt;
            parkolohaz.Kihajtott += Kihajtott;
            parkolohaz.Behajtott += Behajtas;
            parkolohaz.NemEngedelyezett += nincsEngedely;
            parkolohaz.MarBentVan += marbentvan;
            parkolohaz.Elutasitva += Elutasit;
            parkolohaz.HelyFelszabadult += felszabadulthely;
            parkolohaz.NincsBent += nincsbent;

            do
            {
                Console.Write("> ");
                string bemenet = Console.ReadLine().Trim().ToLower();
                string[] adatok = bemenet.Split(" ");
                string rendszam = Console.ReadLine();
                if ((adatok[1] == "be"))
                {
                   
                    parkolohaz.Behajt(rendszam);

                }
                if ((adatok[1] == "ki"))
                {
                    parkolohaz.Kihajt(rendszam);
                   

                }






                else if (bemenet == "q" || bemenet == null) fut = false;

                  



            } while (fut);
        }

        private static void nincsbent(string rendszam)
        {
            Console.WriteLine($"{rendszam} rendszámu autó nincs bent a parkolóházba");
        }

        private static void felszabadulthely()
        {
            Console.WriteLine("Új hely szabadult fel");
        }

        private static void Elutasit()
        {
            Console.WriteLine("Nincs Szabad hely");
        }

        private static void marbentvan(string rendszam)
        {
            Console.WriteLine($"Az Auto már le van parkolva");
        }

        private static void nincsEngedely(string rendszam)
        {
            Console.WriteLine($"A {rendszam} rendszám nincs engedélyezve");
        }

        private static void Kihajtott(string rendszam, int perc, int dij)
        {
            Console.WriteLine( $"[KI] {rendszam} kihajtottt: {perc} perc, {dij} Ft ");
        }

        private static void Parkolohaz_Megtelt()
        {
            Console.WriteLine( "A Parkolohaz megtelet");
        }



        private static void Behajtas(string rendszam)
        {
            Console.WriteLine( $"[BE] {rendszam} behajtott, szabad helyek: {parkolohaz.Kapacitas - parkolohaz.BentAlloAutok.Count}");
        }
    }
}
