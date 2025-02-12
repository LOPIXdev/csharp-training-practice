using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 * Proje Adı: Telefon Numarası Formatı ve Sağlayıcı Analizi
Amaç:
Kullanıcıdan bir telefon numarası alınacak. Bu numara doğrulanacak, formatı kontrol edilecek ve ardından numaranın 
hangi ülkeye ait olduğu belirlenecek. Ayrıca, numara başındaki ülke kodu ve sağlayıcı (operatör) bilgisi de verilecek.

Adımlar:

Kullanıcıdan Telefon Numarası Alınması:
Konsoldan kullanıcıdan bir telefon numarası alınacak. Kullanıcıdan uluslararası formatta 
(örneğin, +90 555 555 5555) bir numara istenecek.

Format Kontrolü:
Numaradaki format kontrol edilecek. Başında "+" işareti olup olmadığı ve numara uzunluğu kontrol edilecek. 
Eğer geçerli bir formatta değilse, hata mesajı gösterilecek.

Ülke Kodu ve Sağlayıcı Bilgisi:
Telefon numarasının başındaki ülke kodu (+90, +1, vb.) kullanılarak numaranın hangi ülkeye ait olduğu belirlenecek.
Ayrıca, numara başındaki kod ile birlikte bir operatör sağlanacak. Örneğin, Türkiye için 
+90 numarası "Türk Telekom" gibi bir sağlayıcıya ait olabilir.

Sonuçları Yazdırma:
Numaranın geçerli olup olmadığı ve hangi ülkeye ait olduğu bilgisi ekrana yazdırılacak. Eğer geçerli formatta değilse, 
kullanıcıya hata mesajı verilecek.*/


namespace TelefonNo
{
    internal class Program
    {
        static void telefonkontrol (string numara)
        {
            string numara2 = numara.ToString();
            if (numara2.StartsWith("+")) //startswith ve endswith sadece string destekler
            {
            }
            else
            {
                Console.WriteLine("Lutfen + ile baslayan bir numara giriniz");
            }
        }

        static void alankodukontrol (string numara)
        {
            string numara2 = numara.ToString();
            if (numara2.StartsWith("+90"))
            {
                Console.WriteLine("Alan kodu: Türkiye\nSağlayıcı: TurkTelekom");
            }
            if (numara2.StartsWith("+1"))
            {
                Console.WriteLine("Alan kodu: ABD\nSağlayıcı: xCell");
            }
            if (numara2.StartsWith("+49"))
            {
                Console.WriteLine("Alan kodu: Almanya\nSağlayıcı: LycaMobile");
            }
            if (numara2.StartsWith("+33"))
            {
                Console.WriteLine("Alan kodu: Fransa\nSağlayıcı: yMobile");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Desteklenen ülkeler: Türkiye - +90\r\nAmerika Birleşik Devletleri - +1\r\nAlmanya - +49\r\nFransa - +33");
            Console.Write("Lutfen bir telefon numarası girin (ülke ve alan kodu dahil): ");
            string alinanno = Console.ReadLine();
            telefonkontrol(alinanno);
            alankodukontrol(alinanno);
            Console.ReadLine();
        }
    }
}
