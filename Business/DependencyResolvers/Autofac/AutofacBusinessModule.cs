using Autofac;
using Autofac.Extras.DynamicProxy;
using Business.Abstract;
using Business.Concrete;
using Castle.DynamicProxy;
using Core.CrossCuttingConcerns.Caching;
using Core.CrossCuttingConcerns.Caching.Microsoft;
using Core.Utilities.Interceptors;
using Core.Utilities.Security.JWT;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;


//Bu dependency resolvers business katmaındaki injectionlarımızı yönetmek için kullandığımız bir sınıf (sadece bu projeyi ilgilendiren servisler için)

namespace Business.DependencyResolvers.Autofac
//Autofac, .NET'in kendi IoC deposunu çöpe atmaz; onun üzerine kendi yeteneklerini (AOP gibi) ekleyerek onu sarmalar.
//IHttpContextAccessor, IConfiguration gibi Web API'nin en temel yaşamsal servisleri, .NET projesi başlarken
//(Program.cs veya Startup.cs içinde builder.Services.AddHttpContextAccessor()) .NET'in kendi orijinal deposuna(IServiceCollection) eklenir.

// Autofac kurduğunda, Autofac bu orijinal depoyu alır, içine bakar ve "Tamam, .NET'in servisleri burada duruyor," +
// " ben de kendi Business kurallarımı (Interception/Aspect) bunun üzerine kuracağım" der.
{
    public class AutofacBusinessModule : Module //Bu projede kullanılacak IOC injectionları bu projeye özel olanlar için bu global olanı Core katmanı - IOC de
    {
        protected override void Load(ContainerBuilder builder)
        {
            // biri senden ıproductservice isterse ona bir productmanager nesnesi ( bir tane)instanceı newle ver (ıoc -addsingleton)
            builder.RegisterType<ProductManager>().As<IProductService>().SingleInstance();
            builder.RegisterType<EfProductDal>().As<IProductDal>().SingleInstance();

            builder.RegisterType<CategoryManager>().As<ICategoryService>().SingleInstance();
            builder.RegisterType<EfCategoryDal>().As<ICategoryDal>().SingleInstance();

            builder.RegisterType<UserManager>().As<IUserService>();
            builder.RegisterType<EfUserDal>().As<IUserDal>();

            builder.RegisterType<AuthManager>().As<IAuthService>();
            builder.RegisterType<JwtHelper>().As<ITokenHelper>();


            var assembly = System.Reflection.Assembly.GetExecutingAssembly(); //burası autofacin özelliği 

            builder.RegisterAssemblyTypes(assembly).AsImplementedInterfaces()
                .EnableInterfaceInterceptors(new ProxyGenerationOptions()
                {
                    Selector = new AspectInterceptorSelector() //register edilmiş sınıflar ayağa kalktığında onlar için bir interceptor var mı kontrol edip
                                                                //onu o sınnıflara implemente ediyor ?? ai a açklattır 
                }).SingleInstance();

        }
    }
}
