namespace DongulerStaticRecursionCalismasi;

class Program
{
        static void DisplayRandomNumbers()
    {
        Random random = new Random();

        for (int i = 0; i < 5; i++)
        {
            Console.Write($"{random.Next(1, 100) }");

        }
        Console.WriteLine();
    }









    // STATIC METOT
    static void Selamla()
    {
        Console.WriteLine("methds ders 5 ");
    }

    // RECURSIVE VOID METOT
    static void GeriSay(int sayi)
    {
        if (sayi <= 0)
        {
           Console.WriteLine("bitti!");
           return;
        }
        Console.WriteLine(sayi);

        GeriSay(sayi - 1);
    }

    // RECURSIVE RETURN METODU
    static int Topla(int n)
    {
        if (n <= 0)
        {
            return 0;
        }
        return n + Topla(n - 1);
    }



    static void Main(string[] args)
    {
            Console.WriteLine("Generating random numbers:");
            DisplayRandomNumbers();



        Selamla();

        Console.WriteLine("\nGeri sayım:");
        GeriSay(3);

        Console.WriteLine("\nToplam:");
        int sonuc = Topla(4);

        Console.WriteLine(sonuc);
    }
}
