using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode;

            #region Double Değişkenler

            //double applePrice, orangePrice, strawberryPrice, potatoPrice, tomatoPrice;

            //applePrice = 14.85;
            //orangePrice = 20.95;
            //strawberryPrice = 45;
            //potatoPrice = 9.74;
            //tomatoPrice = 6.88;

            //Console.WriteLine("***** Fiyat Listesi *****");
            //Console.WriteLine();

            //Console.WriteLine("--- Elma Birim Fİyatı: " + applePrice);
            //Console.WriteLine("--- Portakal Birim Fiyatı: " + orangePrice);
            //Console.WriteLine("--- Çilek Biirm Fiyatı: " + strawberryPrice);
            //Console.WriteLine("--- Patates Birim Fiyatı: " + potatoPrice);
            //Console.WriteLine("--- Domates Birim Fiyatı: " + tomatoPrice);

            //double appleGram ,orangeGram, strawberryGram, potatoGram, tomatoGram;

            //appleGram = 1.245;
            //orangeGram = 2.65;
            //strawberryGram = 0.75;
            //potatoGram = 4.859;
            //tomatoGram = 3.745;

            //double appleTotalPrice, orangeTotalPrice, strawberryTotalPrice, potatoTotalPrice, tomatoTotalPrice;

            //appleTotalPrice= applePrice * appleGram;
            //orangeTotalPrice = orangePrice * orangeGram;
            //strawberryTotalPrice = strawberryPrice * strawberryGram;
            //potatoTotalPrice = potatoPrice * potatoGram;
            //tomatoTotalPrice = tomatoPrice * tomatoGram;


            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine("Alınan Ürün: Elma - Birim Fiyat: " +applePrice + " -  Gramaj: " + appleGram + " - Toplam Tutar: " + appleTotalPrice);
            //Console.WriteLine("Alınan Ürün: Portakal - Birim Fiyat: " + orangePrice + " -  Gramaj: " + orangeGram + " - Toplam Tutar: " + orangeTotalPrice);
            //Console.WriteLine("Alınan Ürün: Çilek - Birim Fiyat: " + strawberryPrice + " -  Gramaj: " + strawberryGram + " - Toplam Tutar: " + strawberryTotalPrice);
            //Console.WriteLine("Alınan Ürün: Patates - Birim Fiyat: " + potatoPrice + " -  Gramaj: " + potatoGram + " - Toplam Tutar: " + potatoTotalPrice);
            //Console.WriteLine("Alınan Ürün: Domates - Birim Fiyat: " + tomatoPrice + " -  Gramaj: " + tomatoGram + " - Toplam Tutar: " + tomatoTotalPrice);

            //double totalPrice= appleTotalPrice + orangeTotalPrice + strawberryTotalPrice + potatoTotalPrice + tomatoTotalPrice;

            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine("Alışveriş Toplam Tutar: " + totalPrice + " ₺ ");




            #endregion

            #region Char Değişkenler

            //ABCDEFGHIJKLMNOPRS...

            //char symbol;
            //symbol = 'a';
            //Console.WriteLine(symbol);


            #endregion

            #region Klavyeden String Değişkenleri Veri Girişleri

            //string passengerName, passengerSurname, passengerDistrict, passengerCity, passengerIdentityNumber, PassengerAge;

            //Console.Write("Yolcu Adı: ");
            //passengerName = Console.ReadLine();

            //Console.Write("Yolcu Soyadı: ");
            //passengerSurname = Console.ReadLine();

            //Console.Write("Yolcu İlçesi: ");
            //passengerDistrict = Console.ReadLine();

            //Console.Write("Yolcu İli: ");
            //passengerCity = Console.ReadLine();

            //Console.Write("Yolcu Yaşı: ");
            //PassengerAge= Console.ReadLine();

            //Console.Write("Yolcu TC Kimlik No: ");
            //passengerIdentityNumber = Console.ReadLine();


            //Console.WriteLine();
            //Console.WriteLine("***** Yolcu Bilgileri *****");
            //Console.WriteLine("-------------------------");
            //Console.WriteLine("Yolcu TC Kimlik No: " + passengerIdentityNumber + " Yolcu Ad Soyad: " + passengerName +" "+ passengerSurname + " Yolcu Yaşı: " + PassengerAge + " Yolcu Adres: " + passengerDistrict + " / " + passengerCity);






            #endregion


            #region Klavyeden Tam Sayı Girişleri Ve Dönüşümleri


            //int shoesPrice, shirtPrice, trousersPrice, watchPrice, slipperPrice;

            //shoesPrice = 2000;
            //shirtPrice = 4000;
            //trousersPrice = 700;
            //watchPrice = 3500;
            //slipperPrice = 400;


            //int shoesCount, shirtCount, trousersCount, watchCount, slipperCount;

            //Console.Write("Lütfen Aldığınız Ayakkabı Sayısını Giriniz: ");
            //shoesCount=int.Parse(Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Gömlek Sayısını Giriniz: ");
            //shirtCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Pantolon Sayısını Giriniz: ");
            //trousersCount=int.Parse(Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Saat Sayısını Giriniz: ");
            //watchCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Terlik Sayısını Giriniz: ");
            //slipperCount = int.Parse(Console.ReadLine());


            //int totalPrice;
            //totalPrice= shoesCount * shoesPrice + shirtCount * shirtPrice + trousersCount * trousersPrice + watchCount * watchPrice + slipperCount * slipperPrice;


            //Console.WriteLine("Toplam demeniz Gereken Tutar:  " + totalPrice);




            #endregion

            #region Klavyeden Ondalıklı Sayı İşlemleri

            //double exam1, exam2, exam3;

            //Console.Write("Lütfen 1. Sınav Notunu Giriniz: ");
            //exam1 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 2. Notunu Giriniz: ");
            //exam2 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 3. Sınav Notunu Giriniz: ");
            //exam3 = double.Parse(Console.ReadLine());

            //double result;
            //result = (exam1 + exam2 + exam3) / 3;

            //Console.WriteLine();
            //Console.WriteLine("Sınav Sonucunuz: " + result);


            #endregion

            #region Klavyeden Karakter Girişleri

            //char gender;

            //Console.Write("Lütfen Cinsiyet Seçiniz: ");
            //gender = char.Parse(Console.ReadLine());
           
            //Console.WriteLine();
            //Console.WriteLine("Seçtiğiniz Cinsiyet: " + gender);


            #endregion 







        }
    }
}
