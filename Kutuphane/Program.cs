using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 Proje Adı: Kitap Yönetim Sistemi
Amaç:
Kullanıcıdan alınan kitap bilgilerini bir List<Book> koleksiyonunda tutarak, çeşitli işlemler yapacağız.
Bu işlemler, kitap ekleme, kitap silme, kitap arama ve kitapları sıralama gibi işlemleri içerecek. 
Bu proje ile List koleksiyonunun kullanımını iyice kavrayabileceksin.

Proje Taslağı:
Kitap Ekleme: Kullanıcıdan kitap bilgileri alınacak (kitap adı, yazar adı, yayın yılı).
Kitap Silme: Kullanıcı belirli bir kitabı silmek isteyebilir.
Kitap Arama: Kullanıcı kitap adına veya yazara göre arama yapabilir.
Kitapları Sıralama: Kullanıcı, kitapları yayın yılına veya isme göre sıralayabilir.
Kitapları Listeleme: Sistemdeki tüm kitaplar listelenecek.
*/


namespace Kutuphane
{
    class Kitaplar
    {
        private string kitapad;
        private string yazarad;
        private int yayinyil;

        public Kitaplar (string _kitapad, string _yazarad, int _yayinyil)
        {
            kitapad = _kitapad;
            yazarad = _yazarad;
            yayinyil = _yayinyil;
        }

        public override string ToString()
        {
            return $"Kitap adı : {kitapad} - Yazar adı : {yazarad} ({yayinyil})";
        }

        public static void KitapEklemeMetodu(List<Kitaplar> kitaplarmetot1)
        {
            Console.Write("Kitap adini giriniz: ");
            string girilenkitapadi = Console.ReadLine();
            Console.Write("Yazar adini giriniz: ");
            string girilenyazaradi = Console.ReadLine();
            Console.Write("Yayin yilini giriniz: ");
            int girilenyayinyili = int.Parse(Console.ReadLine());
            kitaplarmetot1.Add(new Kitaplar (girilenkitapadi, girilenyazaradi, girilenyayinyili));
            Console.WriteLine("Kitabı başarıyla eklediniz!");
        }

        public static void KitapSilmeMetodu(List<Kitaplar> kitaplarmetot2)
        {
            Console.Write("Silmek istediginiz kitabin adini giriniz: ");
            string silinmekistenenkitap = Console.ReadLine();
            Kitaplar silinecekkitap = null;
            foreach (var kitap in kitaplarmetot2)
            {
                if (kitap.kitapad == silinmekistenenkitap)
                {
                    silinecekkitap = kitap;
                }
            }

            if (silinecekkitap != null)
            {
                kitaplarmetot2.Remove(silinecekkitap);
                Console.WriteLine(silinecekkitap + " İsimli kitap başarıyla silindi.");
            }
            else
            {
                Console.WriteLine(silinmekistenenkitap + " Bulunamadı");
            }
        }

        public static void KitapAramaMetodu (List<Kitaplar>kitaplarmetot3)
        {
            Console.WriteLine("Hangi yöntemle arama yapmak istersiniz? Seçiniz");
            Console.WriteLine("1-Kitap adına göre arama\n2-Yazar adına göre arama\n3-Ana menüye dön");
            char alinanrakamarama = char.Parse(Console.ReadLine());
            switch (alinanrakamarama)
            {
                case '1':
                    {
                        Console.Write("Aramak istediginiz kitabın adını giriniz: ");
                        string kitapadiarama = Console.ReadLine();
                        foreach (var ara in kitaplarmetot3)
                        {
                            if (ara.kitapad.Equals(kitapadiarama))
                            {
                                Console.WriteLine("Aradığınız kitap bulundu.. Kitap bilgileri:");
                                Console.WriteLine(ara.kitapad + ara.yazarad + ara.yayinyil);
                            }
                            else
                            {
                                Console.WriteLine("Aradığınız kitap bulunamadı");
                            }
                        }
                        break;
                    }
                case '2':
                    {
                        Console.Write("Aramak istediginiz yazarin adini giriniz: ");
                        string yazaradiarama = Console.ReadLine();
                        foreach (var ara in kitaplarmetot3)
                        {
                            if (ara.yazarad.Equals(yazaradiarama))
                            {
                                Console.WriteLine("Aradığınız yazara ait kitap bulundu. Kitap bilgileri:");
                                Console.WriteLine(ara.kitapad + ara.yazarad + ara.yayinyil );
                            }
                            else
                            {
                                Console.WriteLine("Aradığınız yazara ait kitap bulunamadı");
                            }
                        }
                        break;
                    }
                case '3':
                    {
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Yanlış tuşlama yaptınız");
                        break;
                    }
            }
        }
        
        public static void KitaplariGosterMetot (List<Kitaplar>kitaplarmetot4)
        {
            foreach (var goster in kitaplarmetot4)
            {
                Console.WriteLine(goster);
            }
        }


        //************************************************************************
        }
    internal class Program
    {
       

        

        static void Main(string[] args)
        {
            Console.WriteLine("Kitap sistemine hoşgeldiniz. Lütfen yapmak istediğiniz işlemi seçiniz..");
            DON:
            List<Kitaplar> kitaplardizi = new List<Kitaplar>();
            
            Kitaplar kitaplarmainclass = new Kitaplar("C# Programming", "John Doe", 2020);
            while (true)
            { 
            Console.WriteLine("1-Kitap ekleme\n2-Kitap silme\n3-Kitap arama\n4-Kitapları sıralama\n5-Kitapları listeleme\n6-Çıkış");
                string alinanrakam = Console.ReadLine();


                switch (alinanrakam)
            {
                case "1":
                    Kitaplar.KitapEklemeMetodu(kitaplardizi);
                    break;
                case "2":
                    Kitaplar.KitapSilmeMetodu(kitaplardizi);
                    break;
                case "3":
                    Kitaplar.KitapAramaMetodu(kitaplardizi);
                    break;
                case "4":
                    Console.WriteLine("SOON");
                    break;
                    case "5":
                    Kitaplar.KitaplariGosterMetot(kitaplardizi);
                    break;
                    case "6":
                    Console.WriteLine("Çıkış yapılıyor");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Yanllış tuşlama yaptınız. Ana menüye aktarılıyorsunuz..");
                    goto DON;
            }
                }
        }

    }
}
