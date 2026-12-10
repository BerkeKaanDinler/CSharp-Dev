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

var number2 = new Number()
{
    SingleNumber = 20,
    Description = "20 sayısını ele alacağım" ,
    Count = 100
};


var number3 = new Number(55,"55 sayısını dikkate al.");




Console.WriteLine($"Number: {number.SingleNumber}");
System.Console.WriteLine($"Count: {number.Count}");

System.Console.WriteLine($"number: {number2.SingleNumber}");
System.Console.WriteLine($"count: {number2.Count}");

System.Console.WriteLine($"number: {number3.SingleNumber}");
System.Console.WriteLine($"count: {number3.Count}");

var deneme = new Number(25, "Constructor denemesi");
Console.WriteLine($"Sayı: {deneme.SingleNumber}, Count: {deneme.Count}");

Console.ReadKey();
