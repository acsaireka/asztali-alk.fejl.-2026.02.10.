namespace Metodus3
{
    internal class Program
    {
        static void ErtekAtadas(int szam)
        {
            szam = 999;
            Console.WriteLine($"Benső: {szam}");
        }

        static void RefAtadas(ref int szam)
        {
            szam = 888;
            Console.WriteLine($"Benső: {szam}");
        }

        static void Main(string[] args)
        {
            int ertek = 123;

            Console.WriteLine("=== ÉRTÉK ÁTADÁS ===");
            Console.WriteLine($"Külső előtte: {ertek}");
            ErtekAtadas(ertek);
            Console.WriteLine($"Külső utána: {ertek}");

            Console.WriteLine("\n=== REFERENCIA ÁTADÁS ===");
            Console.WriteLine($"Külső előtte: {ertek}");
            RefAtadas(ref ertek);
            Console.WriteLine($"Külső utána: {ertek}");
        }
    }
}
