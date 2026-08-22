using Core.Utilities.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Business
{
    public class BusinessRules
    {
        //Static dedik çünkü bu da bir tool olacak newleme ihtiyacı yok tekrar tekrar
        public static IResult Run(params IResult[] logics)  //logics kelimesi sadece method içnde kullanılan isimlendirme (Product product) gibi
        //params diyince Run methoduna istediğimiz kadar IResult nesnesi/outputu parametre olarak verebiliriz hepsini arrayde saklar 
        // Burada Run methdu IResult interface'ini implement etmiş nesneler bekler. bir metot ismi yazmana izin vermez, hata fırlatır
        //.Önce CheckIfProductNameExists() metodu çalışıyor, bir IResult nesnesi üretiyor ve Run metoduna o üretilen nesne gidiyor.
        // O nesnelerin içindeki iş kodları (metotlar) ise Run metodunun gövdesinde sırayla çağrılır.
        //Business Layerda kullanımı  Run(new CheckSuccess(), new CheckValid())
        {
            foreach (var logic in logics)
            {
                if (!logic.Success)
                {
                    return logic;
                }
            }

            return null;
        }

        //----  RUN METHODU İÇİNE DOĞRUDAN METOT GÖNDERMEK - DELEGASYON ----- (Func ve Action)

        //public static IResult Run(params Func<IResult>[] logics) //Func<IResult> -> "Geriye IResult dönen herhangi bir metot" demektir.
        //{
        //    foreach (var logic in logics)
        //    {
        //        // DİKKAT: Metot henüz çalışmadı! 
        //        // logic() diyerek metodu ŞİMDİ (Run içinde) tetikliyoruz (Invoke ediyoruz).
        //        IResult result = logic();

        //        if (!result.Success)
        //        {
        //            return result; // Hata varsa hemen dön
        //        }
        //    }
        //    return new SuccessResult();  //Retrurnler method static Iresult olduğu için Iresult nesnesi döner 
        //}

        //Businessta kullanımı -->

        //public IResult Add(Product product)
        //{
        //    // DİKKAT: Parantez açıp metodu ÇALIŞTIRMIYORUZ! 
        //    // Metodun kendisini bir paket/delege halinde Run'a teslim ediyoruz.
        //    IResult result = BusinessRules.Run( () => CheckIfProductNameExists(product.ProductName),
        //                                        () => CheckIfCategoryLimitExceeded(product.CategoryId));

        //    if (result != null) return result;
        //}

        //Çalışma Farkı -->

        //Nesne Gönderdiğinde(Eski Hali):
        //        Program Add metoduna girer.

        //        CheckIfProductNameExists(...) metodu hemen o saniyede çalışır ve içindeki GetAll().Any() sorgusunu veri tabanına atar.

        //        Çıkan sonuç (SuccessResult veya ErrorResult nesnesi) Run metoduna parametre olarak gider.

        //        Run metodu sadece gelen nesnelerin içine bakar.

        //Metot Gönderdiğinde(Yeni Hali):
        //        Program Add metoduna girer.

        //        CheckIfProductNameExists metodu henüz ÇALIŞMAZ.Sadece "çalıştırılmaya hazır bir görev" olarak Run metodunun içine paketlenip gönderilir.

        //        Run metodu döngüye (foreach) başlar.

        //        İlk sıradaki metodu logic() diyerek Run metodunun içindeyken tetikler.

        //        Veri tabanı sorgusu tam o anda, yani Run metodunun gövdesinin içindeyken atılır. Metot (Delege) Yönteminde: Run metoduna sadece metotların adresleri gider. Run içeride Kural1()'i çalıştırır.
        //        Hata aldığını gördüğü an return yapar ve fonksiyon biter. Kural2, 3, 4, 5 asla çalıştırılmaz. Veri tabanına boş yere 4 sorgu atmaktan kurtulursun

    }
}
