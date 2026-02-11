namespace Metodus2
{
    internal class Program
    {
        static void Rendeles(string termeknev, int mennyiseg = 1, decimal kedvezmeny = 0m)
        {
            decimal osszeg = mennyiseg * 1000m * (1m - kedvezmeny);
            Console.WriteLine($"{mennyiseg} db {termeknev}: {osszeg:F0} Ft");
        }

        static void Main()
        {
            Console.WriteLine("===Optional argumentek===");
            Rendeles("Eger");
            Rendeles("Billentyűzet");
            Rendeles(termeknev: "Monitor", 2);

            Console.WriteLine("\n=== Named argumentek tetszőleges sorrendben ==="):
            Rendeles(kedvezmeny: 0.2m, mennyiseg: 3, termeknev: "Laptop");

        }
    }
}
