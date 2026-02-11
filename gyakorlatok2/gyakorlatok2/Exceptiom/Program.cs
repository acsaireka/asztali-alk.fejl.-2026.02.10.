namespace Exceptiom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter a number: ");

           // var num = int.Parse(Console.ReadLine()); // veszélyes kód, exception keletkezhet, ha nem számot adunk meg

           // Console.WriteLine($"Square of {num} is {num * num}");
            try
            {
                Console.WriteLine("Enter a number: ");

                var num = int.Parse(Console.ReadLine()); 

                Console.WriteLine($"Square of {num} is {num * num}");
            }
            catch 
            {
                Console.WriteLine("Error occurred");
            }
            finally
            {
                Console.WriteLine("Re-try with a number");
            }
        }
    }
}
