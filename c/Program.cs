using System;

namespace övning
{
    class Program
    {
        static void Main(string[]args)
        {
            Console.WriteLine("Hej du vill hyra hos Biluthyrningsfirma. Vi har en start avgift på 300 kr med 1 kr för varje km. Hur lång sträka skule du vilja köra?");
            int a = int.Parse(Console.ReadLine());
            a = a + 300;
            Console.WriteLine("Du har valt " + a + " kr");

            Console.WriteLine("För varje extara dag du hyr den känst så är det 500 kr");
            int b = int.Parse(Console.ReadLine());
            int c = (b) * 500;
            int kostnad = a + c;

            Console.WriteLine("Din totala kostnad är " + (a + c) + " kr");

        }
    }
}
