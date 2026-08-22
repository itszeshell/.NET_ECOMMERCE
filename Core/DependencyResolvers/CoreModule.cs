using Core.Utilities.IoC;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.DependencyResolvers
{  //Bu class .NET e ait servisleri projeye injection yapmak için kullanıyoruz load methodu bu servisleri kullanmamız için projeye yüklüyor 
    //Core katmanındaki bu dependencyler  bu proje değil genel olarak tüm projelerde gerekli olabilecek .net servislerini injecte etmek için kullanırız 
    public class CoreModule : ICoreModule
    {
        public void Load(IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<IHttpContextAccessor, HttpContextAccessor>(); //Direkt bunu program.cste de yazabilridik
            //Servislerin(örneğin MemoryCache, IHttpContextAccessor vb.) kayıt işlemlerini Program.cs dosyasında 
            //alt alta yüzlerce satır yazarak kalabalık yapmak yerine, bunları CoreModule gibi sınıflara taşıyoruz.

            //Program.cs henüz inşa aşamasında olduğu için de bu modülleri oraya newleyerek verip,
            //    "Al bu sınıfların içindeki" kuralları okuyarak servisleri sisteme yükle" diyoruz.
        }
    }
} 
