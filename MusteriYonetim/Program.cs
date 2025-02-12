using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
/*
 Amaç:
Kullanıcıdan alınan müşteri bilgilerini bir List<Musteri> koleksiyonunda tutarak, müşteri ekleme, silme, arama ve sıralama 
işlemleri yapacağız. Bu proje, List koleksiyonunun kullanımını pekiştirecek ve string metotlarıyla çeşitli manipülasyonlar yapmanı sağlayacak.
Proje Taslağı:
1. Müşteri Ekleme:
Kullanıcıdan aşağıdaki bilgileri alarak sisteme yeni bir müşteri ekleyeceğiz:
Ad
Soyad
E-posta
Telefon numarası
Yöntem:
Kullanıcıdan bu bilgileri Console.ReadLine() ile alacağız ve yeni bir Musteri objesi oluşturup, bu objeyi listeye ekleyeceğiz.
2. Müşteri Silme:
Kullanıcı, belirli bir müşteriyi isim veya e-posta ile arayarak silmek isteyebilir. Eğer aranan müşteri bulunursa, listeden silinecek.
Yöntem:
Listede arama yapmak için Find() veya FindIndex() metodlarını kullanabiliriz. Ardından, bulunan müşteri listeden silinecek.
3. Müşteri Arama:
Kullanıcı, müşteri adını veya e-posta adresini girerek sistemdeki müşterileri arayabilir. Arama sonucunda, bulunan tüm müşteri bilgileri ekrana yazdırılacak.
Yöntem:
Where() metodu ile isim veya e-posta araması yapılacak ve sonuçlar ekrana yazdırılacak.
4. Müşteri Sıralama:
Kullanıcı, müşterileri isme göre alfabetik olarak sıralamak isteyebilir. Ayrıca, telefon numarasına göre sıralama da yapılabilir.
Yöntem:
OrderBy() metodu ile sıralama yapılacak. Hem isim hem de telefon numarasına göre sıralama yapılabilir.
5. Tüm Müşterileri Listeleme:
Sistemdeki tüm müşteriler sıralı veya sırasız olarak ekrana yazdırılacak.
Yöntem:
foreach döngüsü ile listeyi gezip her bir müşterinin bilgilerini ekrana yazdıracağız.
Kullanılacak String Metodları:
Contains() — Müşteri ismi veya e-posta arama.
ToLower() veya ToUpper() — Arama yaparken büyük/küçük harf duyarsız hale getirme.
Substring() — E-posta adresinden domain ayırma.
Replace() — Müşteri telefon numarasındaki özel karakterleri değiştirme.
Trim() — Boşlukları temizleme.
StartsWith() — Müşteri ismiyle arama.
Ekstra Özellikler (İleri Seviye):
E-posta geçerliliği kontrolü: Kullanıcı, sisteme e-posta adresi girerken, geçerli bir e-posta formatı olup olmadığını 
kontrol edebilirsin. */


namespace MusteriYonetim
{
    class MusteriSinif
    {
        private string ad;
        private string soyad;
        private string eposta;
        private string telefonno;

        public MusteriSinif(string _ad, string _soyad, string _eposta, string _telefonno)
        {
            ad = _ad;
            soyad = _soyad;
            eposta = _eposta;
            telefonno = _telefonno;
        }

        public static void MusteriEkleMetod(List<MusteriSinif> musteriekledizi)
        {
            Console.WriteLine("Musteri adini giriniz:");
            string alinanad = Console.ReadLine();
            Console.WriteLine("Musteri soyadini giriniz:");
            string alinansoyad = Console.ReadLine();
        
        TEKRARMAIL:
            Console.WriteLine("Musteri e posta giriniz: ");
            string alinanmail = Console.ReadLine();
            if (!alinanmail.Contains("@"))
            {
                Console.WriteLine("Mailinizde @ sembolü bulunmak zorunda. Lütfen tekrar deneyiniz.");
                goto TEKRARMAIL;
            }
        TEKRARNUMARA:
            Console.WriteLine("Musteri telefon numarasini giriniz (+ile baslayacak)");
            string alinantelefon = Console.ReadLine();
            if (!alinantelefon.StartsWith("+"))
            {
                Console.WriteLine("Telefon numaraniz + ile baslamak zorunda. Tekrar deneyiniz");
                goto TEKRARNUMARA;
            }
            musteriekledizi.Add(new MusteriSinif(alinanad, alinansoyad, alinanmail, alinantelefon));
        }

        public static void MusteriSilMetod(List<MusteriSinif> musterisildizi)
        {
            Console.WriteLine("Silmek istediğiniz musterininin adini ve soyadini giriniz");
            string silinecekadvesoyad = Console.ReadLine();
            MusteriSinif silinecekmusteri = null;
            foreach (var sil in musterisildizi)
            {
                string adsoyad = string.Concat(sil.ad, " ", sil.soyad);
                if (adsoyad == silinecekadvesoyad)
                {
                    silinecekmusteri = sil;

                }
            }
            if (silinecekmusteri != null)
            {
                musterisildizi.Remove(silinecekmusteri);
                Console.WriteLine("Musteri basariyla silinmistir");
            }
            else
            {
                Console.WriteLine("Bu müşteri listede yok");
            }
        }

        public static void MusteriAramaMetodu(List<MusteriSinif> musteriaradizi)
        {
            Console.WriteLine("Aradığınız müşterinin adını giriniz: ");
            string aramusteriad = Console.ReadLine().ToLower().Trim();
            foreach (var ara in musteriaradizi)
            {
                if (ara.ad.ToLower().Trim().Contains(aramusteriad))
                {
                    Console.WriteLine("Aradığınız müşteri bulundu. Bilgileri: ");
                    Console.WriteLine($"{ara.ad}, {ara.soyad}, {ara.telefonno}, {ara.eposta}");
                    break;
                }
                else
                {
                    Console.WriteLine("Aradığınız müşteri bulunamadı");
                }
            }
        }
        public static void MusteriSiralaMetod(List<MusteriSinif>musterisiralasinif)
        {
            Console.WriteLine("Müşterileri nasıl sıralamak istersiniz?");
            Console.WriteLine("1. İsme göre (A-Z)");
            Console.WriteLine("2. Telefon numarasına göre (0-9)");
            string alinanrakamsiralama = Console.ReadLine();
            List<MusteriSinif> siralanamisliste;
            switch (alinanrakamsiralama)
            {
                case "1":
                    siralanamisliste = musterisiralasinif.OrderBy(isimsira => isimsira.ad).ToList();
                    break;
                case "2":
                    siralanamisliste = musterisiralasinif.OrderBy(tlfsira => tlfsira.telefonno).ToList();
                    break;
                default:
                    Console.WriteLine("Geçersiz seçim.");
                    return;
            }
            Console.WriteLine("Sıralanmış müşteri listesi:");
            TumMusterileriGoster(siralanamisliste);
        }

        public static void TumMusterileriGoster(List<MusteriSinif> musterigosterdizi)
        {
                       
            foreach (var goster in musterigosterdizi)
            {
                if (goster != null)
                {
                    int etindex = goster.eposta.IndexOf('@')+1;
                    int noktaindex = goster.eposta.IndexOf('.');
                    string mailsaglayici = goster.eposta.Substring(etindex, noktaindex - etindex);
                    Console.WriteLine($"{goster.ad}, {goster.soyad}, {goster.telefonno}, {goster.eposta}");
                    Console.WriteLine("Mail sağlayıcı: "+ mailsaglayici);
                }
                else Console.WriteLine("Gosterilecek musteri yok"); 
            }
        }
    }

    //**************************************************************************************
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sistemimize hosgeldiniz. Lutfen yapmak istediginiz islemi seciniz.");
            MusteriSinif musterimain = new MusteriSinif(null, null, null, null);
            List<MusteriSinif> MusteriDizi = new List<MusteriSinif>();
            bool dongu = true;
            while (dongu)
            {
                Console.WriteLine("1. Müşteri Ekleme:\r\n2. Müşteri Silme:\r\n3. Müşteri Arama:\r\n4. Müşteri Sıralama:\r\n5. Tüm Müşterileri Listeleme:\r\n6. Çıkış");
                string alinannumara = Console.ReadLine();
                switch (alinannumara)
                {
                    case "1":
                        MusteriSinif.MusteriEkleMetod(MusteriDizi);
                        break;
                    case "2":
                        MusteriSinif.MusteriSilMetod(MusteriDizi);
                        break;
                    case "3":
                        MusteriSinif.MusteriAramaMetodu(MusteriDizi);
                        break;
                    case "4":
                        MusteriSinif.MusteriSiralaMetod(MusteriDizi);
                        break;
                    case "5":
                        MusteriSinif.TumMusterileriGoster(MusteriDizi);
                        break;
                    case "6":
                        dongu = false;
                        break;
                    default:
                        Console.WriteLine("Yanlış tuşlama yaptınız.");
                        break;

                }
            }

        }
    }
}
