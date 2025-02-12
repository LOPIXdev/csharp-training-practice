using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 * Proje Adı: Kişisel Asistan Uygulaması
Amaç: Kullanıcıya günlük planlama, not alma, hatırlatıcılar ve bazı eğlenceli görevler sunan bir kişisel asistan oluşturmak. Bu uygulama, Dictionary, diziler, string metodları ve sınıfları kullanarak çeşitli işlevsellikler sunacak.

Adım 1: Sınıflar (Class) Oluşturma
Görev (Task) Sınıfı:
TaskName (string) – Görevin adı.
Description (string) – Görevin kısa açıklaması.
DueDate (DateTime) – Görev tamamlanma tarihi.
IsCompleted (bool) – Görevin tamamlanıp tamamlanmadığını gösteren bir işaret.
Kişisel Asistan (PersonalAssistant) Sınıfı:
Bu sınıf, kullanıcıya ait görevleri tutmak için bir List<Task> kullanacak. Ayrıca, kullanıcıya günlük, haftalık ve aylık görevleri gösteren metotlar içerecek.
Adım 2: Görev Ekleme ve Listeleme
Görev Ekleme:
Kullanıcı, yeni bir görev eklerken görev adı, açıklama, bitiş tarihi gibi bilgileri girecek.
Kullanıcı, DateTime.TryParse ile tarih bilgisini düzgün alacak.
Görev Listeleme:
Tüm görevleri listeleyebilir. Görevlerin tamamlanıp tamamlanmadığı bilgisi de kullanıcıya sunulacak.
Adım 3: Görev Durumunu Güncelleme ve Arama
Görev Tamamlama:
Kullanıcı bir görevi tamamladığında, görev IsCompleted özelliği true olacak şekilde güncellenecek.
Görev Arama:
Kullanıcı, görev adını veya açıklamasını içeren görevleri arayabilecek. string.Contains() gibi metodlar kullanılabilir.
Adım 4: Hatırlatıcılar ve Notlar
Hatırlatıcı:
Kullanıcıya belirli bir saatte hatırlatma yapılacak. Örneğin, “Saat 3:00'te öğle arası” şeklinde bir hatırlatma.
Hatırlatıcı, DateTime sınıfını kullanarak, belirli bir saat geldiğinde kullanıcıya bildirim verecek.
Notlar:
Kullanıcı, kişisel notlar alabilir ve bunları listeleyebilir.
string metodlarıyla notlar üzerinde arama ve düzenleme işlemleri yapılabilir.
Adım 5: Günlük, Haftalık ve Aylık Planlar
Günlük Plan:
Kullanıcı, günlük görevlerini görüntüleyebilir.
DateTime.Today ile o günün görevleri listelenecek.
Haftalık Plan:
Kullanıcı, haftalık görevlerini görüntüleyebilir.
DateTime.Now.AddDays(-7) ve DateTime.Now.AddDays(7) gibi yöntemlerle haftanın görevleri hesaplanacak.
Aylık Plan:
Kullanıcı, aylık görevleri görüntüleyebilir.
DateTime.Now.AddMonths(1) ile bir sonraki ayın görevlerini listeleyebilir.
Adım 6: Diziler ve String İşlemleri
Görev Türleri
Kullanıcı, her görev için bir tür seçebilir (Örneğin: "Ev", "İş", "Eğlence").
Görev türlerini bir dizi içerisinde saklayarak türlere göre görevleri listeleyebilirsiniz.
Metin Düzenleme ve Arama:
Kullanıcı, görev açıklamalarında veya notlarda belirli bir kelimeyi arayabilir. string.Contains(), string.IndexOf() gibi string metodlarını kullanarak bu işlemi gerçekleştirebilirsiniz.
Adım 7: Kişisel Asistan Menü Seçenekleri
Kişisel asistan kullanıcıya aşağıdaki gibi bir ana menü sunar:

1. Yeni Görev Ekle
2. Görev Listesi
3. Görev Arama
4. Görev Tamamlama
5. Hatırlatıcı Ekle
6. Not Ekle
7. Günlük Plan
8. Haftalık Plan
9. Aylık Plan
10. Çıkış
Her Seçenek İçin Detaylar:
Yeni Görev Ekle:
Kullanıcı yeni bir görev ekler. Görev adı, açıklama ve bitiş tarihi bilgileri alınır.
Görev Listesi:
Kayıtlı olan tüm görevler listelenir. Tamamlanmış ve tamamlanmamış görevler ayrılır.
Görev Arama:
Kullanıcı, görevlerin adlarına veya açıklamalarına göre arama yapabilir.
Görev Tamamlama:
Kullanıcı, tamamladığı görevleri işaretler (tamamlanmış görevlerin listede yer alması sağlanır).
Hatırlatıcı Ekle:
Kullanıcı belirli bir saatte hatırlatıcı oluşturur.
Not Ekle:
Kullanıcı, kişisel notlarını kaydedebilir ve listeleyebilir.
Günlük Plan:
Kullanıcı, o günün görevlerini görüntüler.
Haftalık Plan:
Kullanıcı, haftalık planına göz atar.
Aylık Plan:
Kullanıcı, bir ay boyunca yapılacak görevleri görüntüler.
Çıkış:
Kullanıcı, uygulamadan çıkış yapar.
Ekstra Özellikler (Opsiyonel)
Rastgele Eğlenceli Görevler:
Uygulama, kullanıcıya eğlenceli bir görev rastgele sunar. Örneğin: "Bir şarkı söyle!", "5 dakika meditasyon yap!" gibi.
Kişisel Asistan İstatistikleri:
Kullanıcı, tamamladığı görev sayısı, ertelenmiş görev sayısı gibi istatistikleri görüntüleyebilir.
Önerilen Metotlar:
GörevEkle(): Yeni görev ekler.
GörevListele(): Tüm görevleri listeler.
GörevAra(): Görev adı veya açıklamasına göre arama yapar.
GörevTamamla(): Görevi tamamlanmış olarak işaretler.
HatırlatıcıEkle(): Belirli bir saatte hatırlatma ekler.
NotEkle(): Kullanıcıya not ekleme imkanı verir.
PlanListele(): Günlük, haftalık veya aylık planları listeler.
*/

namespace KisiselAsistan
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
