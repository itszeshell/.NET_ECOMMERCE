using Core.Utilities.Results;
using FluentValidation;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.CrossCuttingConcerns.Validation
{
    //Bu bir validatiion tool aspect değil - aspect bu toolu çağıran sınıf
    //Aspect'ler (örneğin ValidationAspect), sadece bir metodun öncesinde, sonrasında veya hata verdiğinde araya giren (interceptor) tetikleyicilerdir.
    //Aspect'in görevi "doğrulama yapmak" değildir; görevi "doğrulama yapacak olan sınıfı (yani ValidationTool'u) doğru zamanda çağırmaktır".
    //Asıl işi (iş kurallarını işletmeyi) her zaman Tool sınıfları yapar.
    public static class ValidationTool // static class çünkü tool clasları uygulamada bir kere instance olarak oluşur tekrar tekrar newlenmez 
    {

        //var context = new ValidationContext<Product>(product); //Eğer context'i validator içinde new'lemeye çalışsaydık,validator sınıfı dışarıdan gelecek olan product nesnesine bağımlı hale gelirdi.
        //                                                       // Bu yapıda değişken olan ValidationContext<Product>(product) <T>(arg) kısmı o yüzden bunu  tüm projelerde kullanabilir tool yapalım Core katmanında 
        //ProductValidator productValidator = new ProductValidator();
        //var result = productValidator.Validate(context); //result değişkeni, FluentValidation kütüphanesine ait ValidationResult tipinde bir nesne alır.
        //                                                 //Bu nesne sadece "doğru/yanlış" cevabı taşımaz, içinde doğrulamayla ilgili tüm detayları barındırır.
        //if (!result.IsValid) //result.IsValid: bool (true/false) bir değerdir. Eğer ürün tüm kurallardan başarıyla geçtiyse true, tek bir kurala bile takıldıysa false olur.
        //{
        //    throw new ValidationException(result.Errors); //Eğer IsValid değeri false ise, geçilemeyen kuralların detaylarını tutan bir listesi firlatır.
        //}
        public static void Validate(IValidator validator , object entity ) //bu methodu evrensel kullanılabimesi için değişken olarak  bir validator(hangi nesneyi validate edecekse )
                                                                           //bir de entity (doğrulanacak nesnenin ne olduğu) parametre verilmeli 
                                                                           // object top tier değişken tipi hepsini tutan ,
                                                                           // IValidator abstracti da fluentte gömülü var biz aynı zamanda ProductValidator methodu ve kuralları bir sınıfta tanımladık
                                                                           // o sınıf da base olarak ProductValidator:AbstractValidator<Product> alıyo buraya parametre vereviliriz mesela bu sınıfı Ivalidator olarak managerda

        {

            var context = new ValidationContext<object>(entity);

            var result = validator.Validate(context);
            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }
        }
    }
}
