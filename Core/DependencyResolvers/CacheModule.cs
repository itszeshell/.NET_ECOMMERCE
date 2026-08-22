using Core.CrossCuttingConcerns.Caching;
using Core.CrossCuttingConcerns.Caching.Microsoft;
using Core.Utilities.IoC;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.DependencyResolvers
{
    public class CacheModule : ICoreModule
    {
        public void Load(IServiceCollection serviceCollection)
        {
            serviceCollection.AddMemoryCache(); //Bu Microsoftun IMemoryCache servisinin kendisini projeye eklemek için
                                                //-- Cachemanager içinde bu servisi innjection yapabilmek için
                                                //.NET'in kendi içinde gelen IMemoryCache arayüzünü uygulamanın IoC Containerına ekler.
                                                //Cachemanager ın çalışabilmesi için çekirdek .NET servisini ayağa kaldırmış olduk cache servisi instanceı oluşturdu direkt 
                                                //Eğer bu satırı yazmazsak, kend MemoryCacheManager ımızda  yapıcı metodunda (constructor) IMemoryCache talep ettiğinde sistem hata verirdi
            
            serviceCollection.AddSingleton<ICacheManager, MemoryCacheManager>(); //Bu da ICacheManagerıma MemoryCachmanager ı injecte etmek istediğimizde bbunu neden?
                                                                                 //Projedeki sınıflar (Manager'lar, Controller'lar) MemoryCacheManager sınıfını hiç bilmez, sadece ICacheManager arayüzünü bilir.
                                                                                 //Şuanki yapıda ICachemManager interfacını temsil eden Manager = kendi oluşturduğumuz  MemoryCacheManager
           //İleride redis kullanımına geçilirse cache için -- serviceCollection.AddSingleton<ICacheManager, RedisCacheManager>(); olarak eklenir 
        }
    }
}
