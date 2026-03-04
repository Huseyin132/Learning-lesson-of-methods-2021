using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            bool a = false;
            if (a == true)
            {
                Console.WriteLine("d==Y");
            }
            else if (a == false)
            {
                Console.WriteLine("Y==y");
            }
            Console.WriteLine("ilk buradan çalışmaya başlar");
           /// metot
            int sonuc = KaresiniAl(2);

            string adiSoyadi = AdiSoyadiBirlestir();
            int sayi1 = Convert.ToInt32(Console.ReadLine());
            int sayi2 = Convert.ToInt32(Console.ReadLine());
            string islemAdi = Console.ReadLine();

            int sonuc2 = DortIslem(sayi1, sayi2, islemAdi);

            bool resitMi = ResitMi(sonuc2);

            if (resitMi)
            {
                Console.WriteLine("Sonuç : Büyüksünüz");
            }
            else if (resitMi == false)
            {
                Console.WriteLine("Sonuç : Küçüksünüz");
            }

            Console.WriteLine(resitMi == true ? "Büyüksünüz" : "Küçüksünüz");

            Console.ReadKey();
        }

        // metotDönüşTipi MetotAdı(degiskenTipi degiskenAdi,degiskenTipi degiskenAdi1)
        //void boş  yani geriye bir şey döndürme

        static int DortIslem(int sayi1, int Sayi2, string islemAdi)
        {
            int sonuc = 0;
            if (islemAdi == "Toplama")
            {
                sonuc = sayi1 + Sayi2;
            }
            else if (islemAdi == "Çıkartma")
            {
                sonuc = sayi1 - Sayi2;
            }
            else if (islemAdi == "Bölme")
            {
                sonuc = sayi1 / Sayi2;
            }
            else if (islemAdi == "Çarpma")
            {
                sonuc = sayi1 * Sayi2;
            }
            return sonuc;
        }

        static bool ResitMi(int yas)
        {
            bool durum;

            if (yas >= 18)
            {
                durum = true;
            }
            else
            {
                durum = false;
            }


            return durum;
        }



        static int KaresiniAl(int sayi1)// metot
        {

            int sonuc = 0;

            sonuc = sayi1 * sayi1;

            return sonuc;
        }

        static string AdiSoyadiBirlestir()
        {
            string adi = "Kemal";
            string soyadi = "Toy";


            return adi + " " + soyadi;
        }

        //üçgenin alanını hesaplayan program yap
    }

}