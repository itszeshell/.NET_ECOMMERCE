using Castle.DynamicProxy;
using Core.CrossCuttingConcerns.Caching;
using Core.Utilities.Interceptors;
using Core.Utilities.IoC;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Aspects.Autofac.Caching
{
    public class CacheAspect : MethodInterception
    {
        private int _duration;
        private ICacheManager _cacheManager;

        public CacheAspect(int duration = 60)
        {
            _duration = duration;
            _cacheManager = ServiceTool.ServiceProvider.GetService<ICacheManager>();
        }

        public override void Intercept(IInvocation invocation)
        {
            // 1. ADIM: Namespace, Sınıf/Arayüz ve Metot adını birleştirir.
            // Örnek Çıktı: Projeismi.Business.IProductService.GetAll 
            // Örnek Çıktı: Projeismi.Business.IProductService.GetById
            // Dikkat: Burada henüz parantezler () veya parametreler YOKTUR.
            var methodName = string.Format($"{invocation.Method.ReflectedType.FullName}.{invocation.Method.Name}");

            var arguments = invocation.Arguments.ToList();

            // 2. ADIM: Metot adının sonuna parantez açıp, parametreleri aralarına virgül koyarak ekler.
            // Örnek: Projeismi.Business.IProductService.GetById(1) 
            // Örnek: Projeismi.Business.IProductService.Getikiparametrelimethod(1,ankara)
            // Not: x?.ToString() ?? "<Null>" kısmı hayat kurtarıcıdır. Parametre null ise hata fırlatmaz.
            // Örnek: Projeismi.Business.IProductService.GetByFilter(<Null>,ankara) şeklinde güvenli bir key oluşur.
            var key = $"{methodName}({string.Join(",", arguments.Select(x => x?.ToString() ?? "<Null>"))})";

            // 3. ADIM: Oluşturulan key Cache'de var mı kontrolü
            if (_cacheManager.IsAdd(key))
            {
                // Cache'de varsa, asıl metodu hiç çalıştırma. Cache'deki veriyi ReturnValue içine koy ve metottan çık.
                invocation.ReturnValue = _cacheManager.Get(key);
                return;
            }

            // 4. ADIM: Cache'de yoksa asıl metodu (örn: veritabanına giden metodu) çalıştır.
            // Metot çalıştıktan sonra ürettiği veri arka planda invocation.ReturnValue içerisine dolar.
            invocation.Proceed();

            // 5. ADIM: Asıl metottan elde edilen bu yeni veriyi, oluşturduğumuz key ve süre (duration) ile Cache'e ekle.
            _cacheManager.Add(key, invocation.ReturnValue, _duration);
        }
    }
}
