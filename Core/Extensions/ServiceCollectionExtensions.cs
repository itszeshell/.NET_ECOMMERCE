using Core.Utilities.IoC;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Extensions
{
    //Extension methodsu yazabilmek için kullanılan yazılan classın static olması ve methodların da static olması zorunlu!!
    public static class ServiceCollectionExtensions //İçinde .Net servicelerini/servis bağımlılıklarını listesini tutan ICollection uygulayan
                                                    //IServicecollection ı inherit aalan sınfıa yeni servis eklemek için extend ediyoruz
    {
        public static IServiceCollection AddDependencyResolvers(this IServiceCollection serviceCollection, ICoreModule[] modules)
        //this burada method parametresi değil !! Hangi interfacei extend edyor onu söyleriz
        //ICoremodule[] modules parametre --> bu bizim içine projemize load etmek istediğimiz .Net servislerini içeren( CoreModule classında tutuyoruz)

        { 
            foreach ( var  module in modules) //PRogram.cste AddDependencyResolvers methodu çalıştığında 
            {
                module.Load(serviceCollection); //ICore implemete eden modül classlarının içindeki
                                                //services.AddSingleton<X, Y>(), services.AddMemoryCache() gibi işlemler vardır.
                                                //Load metodu sadece gidip o satırları okur ve ServiceCollection havuzuna ekler.
            }

            return ServiceTool.Create(serviceCollection); //// Constructor Injection yapamadığımız yerlerde (ASpect attr gibi )bağımlılıkları(CoreModuele içindeki .NEt servisleri gibi )
                                                          //// çözümleyebilmek için ServiceTool statik sınıfına altyapıyı (serviceCollection) göndererek inşa ediyoruz.
        }

    }
}
