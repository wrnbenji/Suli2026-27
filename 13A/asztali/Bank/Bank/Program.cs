namespace Bank
{
    public class Program
    {
        static void Main(string[] args)
        {
            Szamla szamla = new Szamla(100000);
            Bemenet bemenet = new Bemenet();
            Ertestito ertestito = new Ertestito();

            bemenet.KivetKert += szamla.PenzLevetele;
            bemenet.BefizetesKert += szamla.PenzHozzadasa;

            szamla.Befizetve += ertestito.PenzHozzaadas;
            szamla.Kifizetve += ertestito.PenzLevetele;
            
            // TODO (7. feladat): objektumok létrehozása és összekötése
            Console.WriteLine("Írj be összeget (pl.: +5000 befizetés, -2000 kivét, q kilépés):");
            bool fut = true;
            while (fut)
            {
                Console.Write("> ");
                string sor = Console.ReadLine() ?? "q";
                fut = bemenet.Feldolgoz(sor.Trim());
            }
            // TODO (7. feladat): a számlakivonat kiírása
        }
    }
}
