namespace RefOutParamsCalismasi;

class Program
{
   // REF: var olan değişkeni değiştirir
   static void Degistir(ref int sayi)
    {
        sayi = 100;
    }
    
    //OUT: hesaplanan sonucu dışarı aktarır
    static void IkiKatiniBul(int sayi, out int sonuc)
    {
        sonuc = sayi * 2;
    }

    //PARAMS: birden fazla sayıyı kabul eder
    static int Topla(params int[]sayilar)
    {
        int toplam = 0;

        foreach (int sayi in sayilar)
        {
            toplam += sayi;
        }
        return toplam;
    }



    static void Main(string[] args)
    {
        // 1. REF
        int number = 10;
        Degistir(ref number);
        Console.WriteLine($"ref sonucu: {number}");

        // 2. OUT

        IkiKatiniBul(20, out int sonuc);
        Console.WriteLine($"OUT sonucu: {sonuc}");


        // 3. PARAMS
        Console.WriteLine($"params sonucu: {Topla(10,20,30)}");

        // 4. TRY PARSE
        string input = "125";
        bool success = int.TryParse(input, out int parsedNumber);

        Console.WriteLine($"dönüşüm başarılı mı? : {success}");
        Console.WriteLine($"dönüştürülen sayı: {parsedNumber}");
            
        






    }
}



// REF:  mevcut değişkenle çalışır.         E
// değişken önceden değer almış olmalı
// metot yeni değer atamak zorunda değil 
// var olan değişkeni değiştirmek için kullanılır

// OUT:  metottan sonuç aktarmak için kullanılır.
// önceden değer alması gerekmez
// metot çıkmadan önce değer atamalı
// metottan ek sonuç almak için kullanılır
