using Autofac.Core;
using Core.Entities;
using Core.Utilities.IoC;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Core.CrossCuttingConcerns.Caching.Microsoft
{ //Microsoftun kendi libindeki caching yapsını kullanıcaz -- memorydecachleniyo direkt sunucuda a
  //ma uzak sunucuda redis gibi caching yapılar için ayr bi manager yazılabilri
    public class MemoryCacheManager : ICacheManager
    {
        IMemoryCache _memoryCache; //Microsoftun cachleme servisi bu direkt managera injecte ettik 

        public MemoryCacheManager()
        {
            _memoryCache= ServiceTool.ServiceProvider.GetService<IMemoryCache>(); 
        }
        //!!!! MİMARİ HATA VAR !!
        //Manager Sınıflarında: .NET o servisi zaten tanıdığı için yapıcı metoda(constructor) otomatik olarak yollar.
        //Bu yüzden Manager'da ServiceTool kullanmak gereksizdir ve mimari bir hatadır.

        //Aspect Sınıflarında: Sınıfı.NET'in DI mekanizması değil, araya giren proxy (kesici) kütüphaneler ürettiği için
        //constructor'a dışarıdan servis gönderilemez.Bu yüzden Aspect'in içinde o servise ulaşmak için ServiceTool kullanmak zorunludur.
        //Yani burada IMemoryCache servisini seervice tool ile aspecti yazarken constructor olarak tanımlamamız lazım. 
        //Çünkü Cache Aspect: sistemdeki hazır, yapılandırılmış Cache nesnesi lazım. Onu newleyemez , o yüzden gidip havuzdan ServiceTool ile çekmelidir.
        public void Add(string key, object value, int duration)
        {
            _memoryCache.Set(key, value, TimeSpan.FromMinutes(duration)); //IMemoryCache servisinin set methoduna parametre olarak Add methoduna
                                                                          //gelen paramlar gelecek 
        }

        public T Get<T>(string key)
        {
            return _memoryCache.Get<T>(key);
        }
        //Adapter Pattern
        //Burada method üstüne aynı method yazıp kullanmamız direkt  _memoryCache.Get<T>(key); bunu kullanmamız bağımlılık azaltmak için 
        // _memoryCache.Get<T>(key); bu method microsoft servisinin methodu bunu kullanırsak projede hardcoded ve ileri
        // IMemoryCache(microsoft) u değiştirmek istersek her yerde bu methodları değiştirmek gerekebilir (yeni servisin içindeki method tanımları farklı olabilir )
        //Ama aynı isimli başka bir Cachemanager methodu içine koyarsak ileride sadece bu managerlar içinde yeni servisin methodlarına göre değişiklik yapmak yetecek
        public object Get(string key)
        {
            return _memoryCache.Get(key);
        }

        public bool IsAdd(string key)
        {
            return _memoryCache.TryGetValue(key, out _); // cachede bu key var mı diye kontrol et değer döndürmesin diye "out _ " yazdık 
        }

        //Microsoft, IMemoryCache içerisindeki tüm verileri liste halinde çekebileceğimiz public (açık) bir metot sunmaz.
        //Veriye ulaşmak için o verinin "Key" (Anahtar) değerini tam olarak bilmeniz gerekir. 
        //Ancak  bu metot, arka planda C#'ın hafızayı kurcalama yeteneğini (Reflection) kullanarak gizli listeye sızar, tüm verileri çeker ve
        //sizin verdiğiniz kurala (key değerinde istediğimiz Pattern paraetresi geçenleri) uyanları topluca siler.
        public void RemoveByPattern(string pattern)
        {
            // 1. ADIM: .NET 10 İÇİN GİZLİ LİSTEYİ BULMA (_coherentState Mimarisi)
            object cacheEntriesCollection = null;

            var searchFlags = System.Reflection.BindingFlags.Instance |
                              System.Reflection.BindingFlags.NonPublic |
                              System.Reflection.BindingFlags.Public;

            // .NET 10'da (ve 8/9'da) veriler doğrudan MemoryCache içinde değil, "_coherentState" alanında tutulur.
            var coherentStateField = typeof(MemoryCache).GetField("_coherentState", searchFlags);

            // Eğer böyle bir alan yoksa (ki .NET 10'da var) sistemi çökertmeden çık.
            if (coherentStateField == null) return;

            var coherentState = coherentStateField.GetValue(_memoryCache);
            if (coherentState == null) return;

            // Sadece modern .NET mimarisinde kullanılan liste isimleri.
            // CacheAspect'ten "Projeismi..." şeklinde string key geldiği için veriler doğrudan ilk hedefte aranacak.
            string[] modernCollections = {
                "StringEntriesCollection", // .NET 10 String Key öncelikli liste
                "_stringEntries",          // Alternatif Field versiyonu
                "_entries"                 // Non-String (Sayı, Obje) Key'ler için liste
            };

            // Modern listeleri sırayla dene ve veriyi bulduğunda (break) döngüden çık.
            foreach (var collectionName in modernCollections)
            {
                // Önce Property (Özellik) olarak ara
                var prop = coherentState.GetType().GetProperty(collectionName, searchFlags);
                if (prop != null)
                {
                    cacheEntriesCollection = prop.GetValue(coherentState);
                    if (cacheEntriesCollection != null) break;
                }

                // Bulamazsa Field (Alan) olarak ara
                var field = coherentState.GetType().GetField(collectionName, searchFlags);
                if (field != null)
                {
                    cacheEntriesCollection = field.GetValue(coherentState);
                    if (cacheEntriesCollection != null) break;
                }
            }

            // Listeyi bulamadıysak sistemi çökertmeden çık.
            if (cacheEntriesCollection == null) return;

            // 2. ADIM: VERİLERİ TAŞIYACAĞIMIZ LİSTEYİ HAZIRLAMA
            List<ICacheEntry> cacheCollectionValues = new List<ICacheEntry>();

            // 3. ADIM: GİZLİ LİSTEYİ AYIKLAMA
            foreach (var cacheItem in (dynamic)cacheEntriesCollection)
            {
                // KeyValuePair içinden sadece 'Value' kısmını (ICacheEntry) alıyoruz.
                ICacheEntry cacheItemValue = cacheItem.GetType().GetProperty("Value").GetValue(cacheItem, null);
                cacheCollectionValues.Add(cacheItemValue);
            }

            // 4. ADIM: REGEX KURALINI OLUŞTURMA
            var regex = new Regex(pattern, RegexOptions.Singleline | RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // 5. ADIM: KURALA UYANLARI TESPİT ETME
            var keysToRemove = cacheCollectionValues.Where(d => regex.IsMatch(d.Key.ToString())).Select(d => d.Key).ToList();

            // 6. ADIM: EŞLEŞENLERİ SİLME
            foreach (var key in keysToRemove)
            {
                _memoryCache.Remove(key);
            }
        }
    }

    // REFLECTİONKULLANIMI -------------------------------------------
    //Reflection'ın (Yansıma) Temel Yetenekleri
        //Derlenmiş Kodu(Assembly) İnceleme:
            //Projeye ait.dll veya.exe dosyalarının içine çalışma zamanında (runtime) bakarak; içinde hangi sınıfların, arayüzlerin(interface), metotların ve değişkenlerin olduğunu listeleyebilir.

        //Çalışma Zamanında Dinamik Nesne Üretme:
            //Kod yazılırken tipi(sınıfı) belli olmayan bir nesneyi, program çalışırken sadece adından(string türünde) veya tipinden bularak bellekte yaratabilir(Örn: Activator.CreateInstance).

        //Gizli Üyelere(Private/Internal) Sızma:
            //C#'ın katı erişim kurallarını (Access Modifiers) bypass edebilir. private, protected veya internal olarak gizlenmiş özelliklere (property), alanlara (field) ve metotlara erişip okuyabilir veya değiştirebilir.

        //Dinamik Metot Çağırma:
            //Bir sınıfın içindeki metodu, kod tarafında doğrudan ismini yazmadan(nesne.Metot()) çalışma zamanında tetikleyebilir ve içine parametre gönderebilir(Örn: MethodInfo.Invoke).

        //Nitelikleri(Attributes) Okuma:
            //Sınıfların veya metotların üzerine koyduğumuz etiketleri([CacheAspect], [Authorize], [Required] vb.) yakalayarak, bu etiketlerin içindeki parametreleri ve kuralları okuyabilir.

        //Sıfırdan Kod Üretme(Reflection.Emit):
            //En ileri seviye kullanımıdır.Uygulama çalışırken, hafızada anlık olarak yepyeni bir sınıf, metot veya değişken oluşturup bunu doğrudan makine diline (IL koduna) çevirebilir.

        //Mimarilerde Nerelerde Karşımıza Çıkar?
            //Reflection olmasaydı bugün kullandığımız modern.NET mimarilerinin hiçbiri var olamazdı.Arka planda şu sistemler tarafından sürekli kullanılır:

            //Dependency Injection (IoC Containers): Program.cs'e eklediğimiz servislerin (Manager'lar, Dal'lar) yapıcı metotlarına (constructor) bakıp, ihtiyaç duydukları parametreleri otomatik enjekte ederken.

            //AOP (Aspect Oriented Programming): Metotların başına veya sonuna yazdığımız Attribute'ları (Aspect'leri) yakalayıp, araya girerek interceptor(kesici) kodları çalıştırırken.

            //ORM Araçları (Entity Framework, Dapper): Yazdığımız C# sınıflarını (Örn: Product) okuyup, bunları veritabanındaki tablolara ve kolonlara dönüştürürken.

            //Serileştirme (Serialization - JSON/XML): Bir nesneyi JSON formatına çevirirken(veya JSON'dan nesneye çevirirken), o nesnenin içindeki tüm özelliklerin (property) isimlerini ve değerlerini okumak için.
}
