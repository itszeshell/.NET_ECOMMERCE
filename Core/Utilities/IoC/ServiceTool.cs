using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.IoC
{
    public static class ServiceTool
    //ServiceTool, bizim.NET'in servis deposuna (IoC Container) kodun herhangi bir yerinden manuel olarak ulaşıp 
    //"Bana şu servisi ver" diyebilmemizi sağlayan bir anahtardır. Bu tasarım desenine Service Locator Pattern denir.
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        public static IServiceCollection Create(IServiceCollection services)
        {
            ServiceProvider = services.BuildServiceProvider();
            return services;
        }
        //ServiceTool constructor(yapıcı metot) üzerinden 
        // Injection yapamadığın yerlerde(örneğin Aspect'ler, Attribute'lar veya bazı statik metotlar içinde) sisteme kayıtlı servisleri
        //çağırıp kullanabilmen için IServiceProvider'ı yakalayıp statik olarak tutmaya yarar.

    }

}
