using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*Proje Adı: E-posta Adresi Doğrulama ve Analiz
Amaç:
Kullanıcıdan bir e-posta adresi alacak, bu adresin geçerli olup olmadığını ve hangi domain'e ait olduğunu kontrol edeceğiz. 
Ayrıca e-posta adresinin geçerliliğini belirleyecek bir güvenlik kontrolü yapacağız 
(örneğin, @gmail.com gibi belirli bir sağlayıcıya ait olup olmadığını kontrol etmek).

Adımlar:
Kullanıcıdan E-posta Adresi Alınması: Console.ReadLine() ile kullanıcıdan bir e-posta adresi alınacak.
Geçerlilik Kontrolü:
E-posta adresinin geçerli olup olmadığına bakılacak. Bu, @ karakterinin bulunup bulunmadığıyla anlaşılabilir.
E-posta adresinin güvenli olup olmadığı kontrol edilecek. Burada, belirli bir sağlayıcının (örneğin, @gmail.com) kullanılıp kullanılmadığı kontrol edilecek.
Domain Adı Ayıklama:
E-posta adresindeki @ kısmından sonra gelen domain adı (örneğin, gmail) alınacak.
Sonuçları Yazdırma:
E-posta adresinin geçerli olup olmadığı ve güvenli olup olmadığı ekrana yazdırılacak.
Ayrıca, domain adı ekrana yazdırılacak.*/


namespace MailKontrol
{
    internal class Program
    {

        static void Kontrol (string mailkontrol)
        {
            if (mailkontrol.Contains("@"))
            {
                Console.WriteLine("Bağlantınız geçerlidir");
            }
            else
            {
                Console.WriteLine("Bağlantınız geçerli değildir, lütfen tekrar deneyiniz");               
            }
        }

        static void Bolme (string mailbol)
        {
            string mail1 = mailbol;
            if (mail1.Contains("@"))
            {
                int etindex = mail1.IndexOf("@")+1;
                int noktaindex = mail1.IndexOf("." , etindex);  //@'dan sonraki ilk noktayı bulmamıza yardımcı olacaktır.
                //IndexOf(char value, int startIndex) olamlı > int noktaindex = mail1.IndexOf("."); da olabilirdi
                mail1 = mail1.Substring(etindex, noktaindex - etindex);
                Console.WriteLine("Mail adres sağlayıcınız: "+mail1);
            }
        }


        static void Main(string[] args)
        {
            Console.WriteLine("Lütfen mail adresinizi giriniz: ");
            string girilenmail = Console.ReadLine();
            Kontrol(girilenmail);
            Bolme(girilenmail);
            Console.ReadLine();
        }
    }
}
