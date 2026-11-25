namespace Raktarkezeolo
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Raktar raktar = new Raktar(20);
            Kijelzo kijelzo = new Kijelzo();
            bool fut = true;
            kijelzo.Feliratkozik(raktar);

            do
            {
                Console.Write("> ");
                string bemenet = Console.ReadLine().Trim().ToLower();
                string[] adatok = bemenet.Split(" ");
                if ((adatok[1][0] == '+' || int.TryParse(adatok[1].Substring(1), out _)))
                {

                    raktar.Bevetelez(adatok[0], int.Parse(adatok[1].Substring(1)));
                
                }
                if ((adatok[1][0] == '-' || int.TryParse(adatok[1].Substring(1), out _)))
                {

                    raktar.Kiad(adatok[0], int.Parse(adatok[1].Substring(1)));

                }






                else if (bemenet == "q" || bemenet== null) fut = false;

                



            } while (fut);

        }
    }
}
