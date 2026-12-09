/*Sınıf diyagramı, sınıfların yapısını ve birbirleriyle ilişkilerini gösteren bir çizimdir. Nesne yönelimli programlamada kullandığımız UML diyagramlarından biridir.

Örneğin bir Araba sınıfın olsun: 
*/


/* class Araba
{
    public string Marka { get; set; }
    public int Hiz { get; set; }

    public void Hizlan()
    {
        Hiz += 10;
    }
}
*/


using Nesneler1;

Number number = new Number(); // Referans | nesne
number.SingleNumber = -10;
number.Description = "Numaralar üzerinde işlem yapmak üzere tasarlanmış sınıfımızdır.";
number.Count = 0;

Console.WriteLine($"Number: {number.SingleNumber}");
System.Console.WriteLine($"Count: {number.Count}");
