using Castle.DynamicProxy;
using Core.CrossCuttingConcerns.Validation;
using Core.Utilities.Interceptors;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Aspects.Autofac.Validation
{    //aspcet = methodun başında sonunda ya da hata verdiğinde çalışacak kod demek 
    public class ValidationAspect : MethodInterception  //Interceptors dan inherit alıyoruz burada diyoruz ki validation aspect bir metho od interceptionsun sen
                                                        //ve ezmeni istediğim bir method interception virtual methodu var (OnBefore)ne kullanarak ezeceksin kısmını da burada yazıyoruz custom olarak (aspect )
                                                        //bu custom validation aspect de methodinterceptiondaki onbeforeun içini doldurup sadece onun çalışmasını sağlamış olur 
    {
        private Type _validatorType;
        public ValidationAspect(Type validatorType) //bu Validation aspecti productmanagerda kullanırken hangi validator kulllanılacak (hangi kurallarla validasyon yapılacak )
                                                    //onu hemen alttaki methodda uygulaması için parametre olarak veriyoruz servise [ValidationAspect(typeof(ProductValidator))]   

        {
            //defensive coding  
            if (!typeof(IValidator).IsAssignableFrom(validatorType))
           //Validation servisine gönderilen type bir IValidator nesnesi değilse yani XValidator : AbstractValidator<X> değilse hata verir(fluentten geliyo bu yapı)
            {
                throw new System.Exception("bu bir doğrulama sınıfı değil ");
            }

            _validatorType = validatorType;
        }
        protected override void OnBefore(IInvocation invocation) //Onbefore methodinreceptionda da var onun nasıl çalışacağını buraya kodlayıp ona override ettik
        {
            var validator = (IValidator)Activator.CreateInstance(_validatorType);//reflection kodu bu burada Activator.CreateInstance
                                                                                 //bu ValidationAspecte verilen validatorü(PrudctValidator) burada newlenir 
            var entityType = _validatorType.BaseType.GetGenericArguments()[0]; //bu satır validatorün hangi nesne için yazıldığı bilgisini alır
                                                                               //örn  ProductValidator : AbstractValidator<Product> bu validatörün <> kısmındaki bilgi base demek 

            var entities = invocation.Arguments.Where(t => t.GetType() == entityType); //aspectin çağrıldığı methoda(businestaki add methodu mesela) parametre olarak verilenler arasında
                                                                                       //validator olarak verilen nesnedeki <T> kısmı yani basei ile eşlesenleri bulur
                                                                                       //Add(Product product1,Category category1,Product product2) gibi eşleşen birden fazla olabilir
                                                                                       //ya da birden fazla nesne tipinde param olabilir Aspect vallidationu sadece Product olanları seçip uygulmalı
            foreach (var entity in entities)
            {
                ValidationTool.Validate(validator, entity); //buradaki validation tool bizim custom yazdığımız bir class ve ona ait validate methodu(fluent)
                //buradaki validation toola param olarak verlien validator(productvalidator mesela ve onun içindeki kurallar listesi) ValiidationTool olur interceptiona da o gider 
            }
        }
    }
}
