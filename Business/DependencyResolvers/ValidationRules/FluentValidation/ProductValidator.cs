using Entities.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.DependencyResolvers.ValidationRules.FluentValidation
{
    // buradaki abstractvalidator base class yani productvalidator da bir ıvalidator abstractı nesnesi ÖNEMLİ 
    public class ProductValidator : AbstractValidator<Product> //product nesneleri için validation kuralları (validation kuraları direkt nesne yapısı ile koşul ve kısıtlamalardır)
                                                               // business katmanındaki kodlardan farkı methodun çalışması ile ilgili olanlar iş kodu validation nesne ie ilgili kuralar
    {
        public ProductValidator()
        {
            RuleFor(p => p.ProductName).NotEmpty();
            RuleFor(p => p.ProductName).MinimumLength(2);
            RuleFor(p => p.UnitPrice).NotEmpty();
            RuleFor(p => p.UnitPrice).GreaterThan(0);
            RuleFor(p => p.UnitPrice).GreaterThanOrEqualTo(10).When(p => p.CategoryId == 1);// bir numaralı category idsindeki ürünlerin min 10 birim fiyatı olması zorunlu demek

            //özel koşul yaratıp methodla onu da kullanabiliriz fluentte  Must metodu, içine senin yazdığın herhangi bir fonksiyonu (predicate) alabilir.
            RuleFor(p => p.ProductName).Must(StartWithA).WithMessage("Ürün ismi A harfi ile başlamalı"); //burada a ile başlaması gibi bir özel koşul olluşturduk 


        }

        private bool StartWithA(string productName) //bool olması productname a ile başlıyorsa true başlamıyosa false döner  
        {                                    
            return productName.StartsWith("A");// Sen bu metodun içinde sadece StartsWith kullanmak zorunda değilsin. İstersen git veri tabanına bağlan, istersen yapay zekaya sor, istersen 50 satırlık karmaşık bir algoritma yaz.
                                               // Önemli olan tek şey, o metodun günün sonunda geriye true veya false (yani bir bool) dönmesidir.
        }
    }
}
