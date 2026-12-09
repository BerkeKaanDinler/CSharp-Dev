namespace geliştirmeMetotlar;

class Program
{
    // 1. parametresiz void metot
    public static void Selamla()
    {
        Console.WriteLine("Methods dersine hoşgeldiniz!");
    }

    // 2. parametreli void metot
    public static void IsimYaz(string isim)
    {
      Console.WriteLine($"Merhaba {isim}");
    }
    // 3. parametreli ve değer döndüren metot
    public static int Topla(int sayi1, int sayi2)
    {
        int sonuc = sayi1 + sayi2;
        return sonuc;
    }

    public static int Carp(int a, int b)
    {
        int sonuc = a * b;
        return sonuc;
    }
 

    // iki sayı alan metot
    public static double Ortalama(int a, int b)
    {
        double sonuc = (a + b) / 2.0;
        return sonuc;
    }

    // üç sayı alan metot (overloading)

    public static double Ortalama(int a, int b, int c)
    {
        double sonuc = (a + b + c) / 3.0;
        return sonuc;
    }

    //parametreli void metot
    public static void SonucYaz(double ortalama)
    {
        Console.WriteLine($"ortalama: {ortalama:F2}");

    }

    public static double Ortalama(double a, double b, double c, double d)
    {
        double sonuc = (a + b + c + d) / 4.0;
        return sonuc;
    }

       // optional + named arguments birlikte kulanma
       //string ad parametre tanımı, ad: "berke" named argument, ad = "berke" optional parametre için varsayılan değer belirtme.
    static void KullaniciOlustur(
        string ad,
        string email,
        string rol = "User",
        bool aktif = true)
    {
        Console.WriteLine($"Ad: {ad}");
        Console.WriteLine($"e-posta: {email}");
        Console.WriteLine($"Rol: {rol}");
        Console.WriteLine($"aktif: {aktif}");
    }

    // optional parameters
    static void Selamla(string ad, string mesaj = "Merhaba")
    {
        Console.WriteLine($"{mesaj}, {ad}");
    }

    // named arguments
    static void KullanıcıBilgisi(string ad, int yas, string rol = "User")
    {
        System.Console.WriteLine($"ad: {ad}, yaş: {yas}, Rol= {rol}");
    }

    
    // pass by value
    static void SayiyiDegistir(int sayi)
    {
        sayi = 100;
        System.Console.WriteLine($"metot içindeki sayı: {sayi}");

    }

    static int IndirimliFiyat(int fiyat, int indirim = 10)
    {
        int indirimTutari = fiyat * indirim /100;
        return fiyat - indirimTutari;
    }


    // ref kullanımı
    static void Degistir(ref int sayi)
    {
        sayi = 100;
    }


    // out -  metottan dışarıya sonuç aktarma
    // int.TryParse(input, out int number);

    static void IkiKatiniBul(int sayi, out int sonuc)
    {
        sonuc = sayi * 2;
    }


    // params kullanımı
    static int Topla(params int[] sayilar)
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
        System.Console.WriteLine(Topla(10 ,20));
        System.Console.WriteLine(Topla(10, 20, 30));
        System.Console.WriteLine(Topla(1, 2, 3, 4, 5));





        int sonuc;
        IkiKatiniBul(20 ,out sonuc);
        System.Console.WriteLine(sonuc);




        int number = 10;
        Degistir(ref number);
        System.Console.WriteLine(number);




        System.Console.WriteLine(IndirimliFiyat(200));
        System.Console.WriteLine(IndirimliFiyat(200, indirim: 25));









      // 1. optional
      Selamla("berke");
      Selamla("ahmet", "günaydın");

      // 2. named
      KullanıcıBilgisi(
        rol: "admin",
        ad: "berke",
        yas: 21
      );

      // 3. pass by value
     /* int number = 10;
      SayiyiDegistir(number);

      System.Console.WriteLine($"main içindeki sayı: {number}");  */













          KullaniciOlustur("Berke", "berke@example.com");

          KullaniciOlustur(
            "ahmet",
            "ahmet@example.com",
            rol: "admin"
          );


        double sonuc3 = Ortalama(10 , 20, 30, 40);
        SonucYaz(sonuc3);




        double sonuc1 = Ortalama(50, 85);
        double sonuc2 = Ortalama(50, 85, 55);
        SonucYaz(sonuc1);
        SonucYaz(sonuc2);










        Selamla();

        IsimYaz("ahmet");

        int toplam = Topla(15 , 25);

        Console.WriteLine($"Toplam: {toplam}");

        Console.WriteLine($"İki katı: {toplam * 2}");

        int carpım = Carp(10,5);
        Console.WriteLine($"çarpma alıştırması: {carpım}");










    }
}
