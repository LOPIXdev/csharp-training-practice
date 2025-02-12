using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
/*
 Proje Adı: "Kullanıcı Sözlüğü Uygulaması"
Amaç:
Bu projede, kullanıcıların bilgilerini (Ad, Soyad, E-posta, Telefon) içeren 
bir Dictionary<string, string> koleksiyonu oluşturulacak. Kullanıcıya belirli seçenekler sunularak, 
dictionary üzerinde CRUD (Create, Read, Update, Delete) işlemleri yapılacak. Bu süreçte metotlar, diziler, ve string metotları 
aktif olarak kullanılacak.

Yapılacak İşlemler:
Konsol üzerinden aşağıdaki işlemler yapılabilecek:

Kullanıcı Ekleme
Kullanıcıdan ad, soyad, e-posta ve telefon alınır.
E-posta adresi Dictionary’nin key değeri, diğer bilgiler ise value olarak kaydedilir.

Kullanıcıları Listeleme
Dictionary’de kayıtlı tüm kullanıcılar listelenir.
String metotlarıyla (ToUpper, ToLower, PadRight vb.) formatlı bir şekilde gösterilir.

Belirli Bir Kullanıcıyı Getirme
Kullanıcıdan e-posta adresi alınır ve bu e-posta adresine sahip kullanıcı olup olmadığı kontrol edilir.
Eğer kullanıcı varsa, bilgileri gösterilir.

Kullanıcı Bilgilerini Güncelleme
Kullanıcının e-posta adresi baz alınarak, bilgileri güncellenebilir.

Kullanıcı Silme
Kullanıcının e-posta adresi baz alınarak, kayıt silinebilir.

E-posta Adresi Analizi
Kullanıcının e-posta adresinden domain adı (gmail.com, outlook.com vb.) ayrıştırılır.
Eğer e-posta belirli bir domain’e (örn: @gmail.com) aitse, özel bir mesaj gösterilir.
Örnek string metotları: Contains, Split, Substring, Replace, IndexOf, StartsWith, EndsWith

KİŞİ PANELE GİRMESİ İÇİN 3 DENEME HAKKI OLAN ŞİFRESİ OLSUN PANELE GİRDİKTEN SONRA MENÜ AÇILSIN
*/
namespace KullaniciSozlugu
{
    class SozlukClass
    {
        Dictionary<string, string> SozlukDizi = new Dictionary<string, string>();

        public SozlukClass()
        {
            SozlukDizi.Add("ali123", "ali232@gmail.com");
            SozlukDizi.Add("monster.c", "canavaradam@hotmail.com");
            SozlukDizi.Add("kudur22", "mariab77@gmail.com");
            SozlukDizi.Add("xxx123321", "wtfisthis55@outlook.com");
            SozlukDizi.Add("zambakDD", "adana01@gmail.com");
        }
        
        public void KullaniciEkleMetot()
        {
            DON2:
            Console.Write("Eklemek istediginiz kullanicinin kullanici adini giriniz: ");
            string alinankullaniciadi = Console.ReadLine();
            Console.Write("Eklemek istediginiz kullanicinin mail adresini giriniz: ");
            string alinanmail = Console.ReadLine();
            if (!alinanmail.Contains("@"))
            {
                Console.WriteLine("Yanlış mail adresi girdiniz. Lutfen tekrar deneyiniz.");
                goto DON2;
            }
            SozlukDizi[alinankullaniciadi] = alinanmail;
            Console.WriteLine("Kullanici basariyla eklendi..");

        }

        public void KullaniciListeleMetot()
        {
            Console.WriteLine("Kayıtlı kullanıcılar: ");
            foreach (var x in SozlukDizi)
            {
                Console.WriteLine($"Kullanici adi: {x.Key}, Mail: {x.Value}");
            }

        }
        public void KullaniciBilgileriniGetirMetot()
        {
            Console.WriteLine("Getirmek istediginiz kullanicinin kullanici adini giriniz: ");
            string getirilmekistenenkullaniciadi = Console.ReadLine();
            foreach (var x in SozlukDizi)
            {
                if (x.Key == getirilmekistenenkullaniciadi)
                {
                    Console.WriteLine("Aradığınızı kullanıcı bilgileri: "+ x.Key+ " , "+ x.Value);
                }
            }
        }

        public void KullaniciBilgileriGuncelleMetot()
        {
            Console.WriteLine("Güncellemek istediğiniz kullanıcının kullanıcı adını giriniz.");
            string guncellenecekkullanici = Console.ReadLine();
            var koyalistdizi = SozlukDizi.ToList();
            foreach (var x in koyalistdizi)
            {
                if (x.Key == guncellenecekkullanici)
                {
                    Console.WriteLine("Kullanıcının hangi bilgisini güncellemek istersiniz?");
                    DON1:
                    Console.WriteLine("1-Kullanıcı adı \n2-Mail adresi.");
                    string degistirdeger = Console.ReadLine();
                    switch (degistirdeger)
                    {
                        case "1":
                            {
                                Console.WriteLine("Guncellemek istediginiz yeni kullanici adini giriniz. ");
                                string yenikullaniciadi = Console.ReadLine();
                                SozlukDizi.Remove(x.Key);
                                SozlukDizi.Add(yenikullaniciadi, x.Value);
                                Console.Write("Kullanici adi basariyla guncellendi.");
                                break;
                            }
                            case "2":
                            {
                                Console.WriteLine("Guncellemek istediginiz yeni mail adresini giriniz. ");
                                string yenimail = Console.ReadLine();
                                SozlukDizi[x.Key] = yenimail;
                                Console.Write("Mail basariyla guncellendi.");
                                break;
                            }
                        default:
                            Console.WriteLine("Yanlış tuşlama yaptınız. Lütfen tekrar deneyiniz.");
                            goto DON1;
                    }
                }
            }
        }

        public void KullaniciSilMetot()
        {
            Console.Write("Silmek istediginiz kullanicinin kullanici adini giriniz: ");
            string silinecekkullanici = Console.ReadLine();
            if (SozlukDizi.Keys.Contains(silinecekkullanici))
            {
                SozlukDizi.Remove(silinecekkullanici);
                Console.WriteLine(silinecekkullanici + " başarıyla silinmiştir.");
            }
            else
            {
                Console.WriteLine(silinecekkullanici  +  " Bulunamadı");
            }
            
            
        }

        public void MailAnaliziMetot()
        {
            Console.WriteLine("Mailller analiz ediliyor..");
            List<string> mailsaglayicilardizi = new List<string>();
            Console.WriteLine("Sistemde bulunan mail sağlayıcıalrı: ");
            foreach (var x in SozlukDizi)
            {
                if (x.Value.Contains("@"))
                {
                    int noktaindex = x.Value.IndexOf(".");
                    int etindex = x.Value.IndexOf("@") + 1;
                    string mailsaglayici = x.Value.Substring(etindex, noktaindex - etindex);
                    
                    
                    
                    // Eğer sağlayıcı listede yoksa, ekliyoruz
                    if (!mailsaglayicilardizi.Contains(mailsaglayici))
                    {
                        mailsaglayicilardizi.Add(mailsaglayici);
                        Console.WriteLine(mailsaglayici); // Sağlayıcıyı yazdırıyoruz

                    }
                }
                else
                {
                    Console.WriteLine("Mail bulunamamaktadır.");
                }
            }
        }


    }

    //********************************************************************************

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== KULLANICI SÖZLÜĞÜ UYGULAMASI =====");
            Console.WriteLine("Menüye erişebilmek için lütfen kullaıcı adı ve şifrenizi giriniz. 3 hakkınız var");
            string kullaniciadi = "lopi";
            string sifre = "123";
            int kalanhak = 3;
            SozlukClass SozlukMain = new SozlukClass();

            for (int i = kalanhak; i > 0; i--)
            {
                Console.Write("Lütfen kullanıcı adınızı giriniz: ");
                string alinankullaniciadi = Console.ReadLine();
                Console.Write("Lutfen sifrenizi giriniz: ");
                string alinansifre = Console.ReadLine();

                if (alinankullaniciadi != kullaniciadi || alinansifre != sifre)
                {
                    Console.WriteLine("Kullanici adi veya sifre hatali, " + (i - 1) + " Hakkınız kaldı");
                }
                else
                    break;
            }

            Console.WriteLine(kullaniciadi + "Merhaba sistemimize hosgeldin. Lutfen yapmak istedigin islemi sec.");
            bool dongu = true;
            while (dongu)
            { 
            Console.WriteLine("1 - Kullanıcı Ekle\r\n2 - Kullanıcıları Listele\r\n3 - Kullanıcı Bilgisi Getir\r\n4 - Kullanıcı Bilgilerini Güncelle\r\n5 - Kullanıcı Sil\r\n6 - E-posta Adresi Analizi\r\n0 - Çıkış\r\nSeçiminizi yapınız:");
            string menugirilenrakam = Console.ReadLine();
                switch ( menugirilenrakam)
                {
                    case "1":
                        SozlukMain.KullaniciEkleMetot();
                        break;
                        case "2":
                        SozlukMain.KullaniciListeleMetot();
                        break;
                        case "3":
                        SozlukMain.KullaniciBilgileriniGetirMetot();
                        break;
                        case "4":
                        SozlukMain.KullaniciBilgileriGuncelleMetot();
                        break;
                    case "5":
                        SozlukMain.KullaniciSilMetot();
                        break;
                        case "6":
                        SozlukMain.MailAnaliziMetot();
                        break;
                    case "0":
                        dongu = false;
                        break;
                    default:
                        Console.WriteLine("Yanlış tuşlama yaptınız");
                        break;
                }
            }

        }

    }
}

