using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methods_turkcell
{
    class Program
{
    public static void yazdir()
    {
         Console.Write("bu bir metottur");
         Console.WriteLine();
         Console.Write("burası metodun bir başka satırıdır");
         Console.WriteLine();

    }
   
    public static void toplamametodu()
        {
            int sayi1 = 20, sayi2 = 24;
            int toplam = sayi1 + sayi2;
            Console.Write(toplam);
        }
    public static void yazıbosluk()
    {
        Console.WriteLine();
        Console.Write("************");
        Console.WriteLine();
    }
    public static void ardisiksayilar()
        {
            for (int i = 0; i <=10; i++)
            {
                Console.Write(i + " ");
            }
        }
        public static void hopHop()
        {
            for (int i = 1; i <= 15; i++)
            {
                Console.WriteLine($"15 kere hop: {i}");
            }
        }



        public static void MetinYaz(string p)
        {
            Console.Write("***********");
            Console.WriteLine();
            Console.Write(p);
            Console.WriteLine();
            Console.Write("************");
            Console.WriteLine();

        }
        
        public static void MetinYaz2(string parametre)
        {
            Console.Write("-------");
                Console.WriteLine();
                Console.Write(parametre);
                Console.WriteLine();
                Console.Write("--------");
                Console.WriteLine();


        }




        public static int toplama()
        {
            int sayi1, sayi2, sonuc;
            sayi1 = 20;
            sayi2 = 344;
            sonuc = sayi1 + sayi2;
            return sonuc;


        }


        public static int toplam(int s1,int s2)
        {
            int sonuc;
            sonuc = s1 + s2;
            return sonuc;
        }

        public static int ortalama(int s1, int s2)
        {
            int sonuc = (s1 + s2) / 2;
            return sonuc;

        }
        public static int ortalama(int s1, int s2, int s3)
        {
            int sonuc = (s1 +s2 + s3) / 3;
            return sonuc;
        }


             static void Main(string[] args)
              {
                  // overloading 
               //Console.WriteLine("ortalama: " + ortalama(50,85));  
               Console.WriteLine(ortalama(50,85,55));
                Console.Read();






             //  parametreli geriye değer döndüren metot
             //Console.Write("toplam: " + toplam(10,15));
             int sayi1, sayi2;
             Console.Write("1. sayıyı giriniz: ");
             sayi1 = Convert.ToInt32(Console.ReadLine());
             Console.Write("2. sayıyı giriniz: ");
             sayi2 = Convert.ToInt32(Console.ReadLine());
             Console.WriteLine("sonuç: " + toplam(sayi1, sayi2));
             Console.WriteLine("sonuc kendim: " +toplam(5,1));
             Console.Read();



                     /* yazdir();
                      //Console.WriteLine("*********");
                     // Console.WriteLine();
                     yazıbosluk();
                      yazdir();
                      yazıbosluk();
                      toplamametodu();
                      yazıbosluk();
                      anaSiken();
                      yazıbosluk();
                      ardisiksayilar();                   
                      Console.Read();   */




                        // void metotlarda paraametre kullanımı
                  Console.Write("adınızı giriniz: ");
                  string ad = Console.ReadLine();


            
                        MetinYaz("Merhaba turkcell dersleri");
                         MetinYaz2(ad);

              }
}
}
