using Business.Constants;
using Castle.DynamicProxy;
using Core.Extensions;
using Core.Utilities.Interceptors;
using Core.Utilities.IoC;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Runtime.ConstrainedExecution;
using System.Security.Claims;
using System.Text;

namespace Business.BusinessAspects.Autofac
{ 

    //Cüzdan(Analoji) = ClaimsPrincipal(.NET Sınıfı) = HttpContext.User(Controller'daki karşılığı)
    
    //Sürecin tam olarak senin dediğin gibi aktığını son bir kez adım adım vizyona dökelim:

    //    İstek Gelir: Tarayıcı(veya mobil uygulama), Header kısmına JWT Token'ını koyarak HTTP isteğini sunucuya gönderir.

    //    Kapıdaki Güvenlik(.NET Middleware): .NET'in güvenlik katmanı isteği havada yakalar.
    //    Token'ın sonundaki imzayı doğrular. "Mühür sağlam(signing creds validasyonu), bu ferman geçerli" der.

    //    Paketi Açma: Token'ın ortasındaki Payload (Base64 kodlu) kısmını okur.

    //    Cüzdana Doldurma: Oradaki Role: Admin, NameIdentifier: 15, Email: kullanici @test.com gibi bütün bilgileri
    //    tek tek o bahsettiğimiz Claim (Kimlik satırı) nesnelerine çevirir.Yepyeni bir ClaimsPrincipal (Cüzdan) nesnesi oluşturup hepsini içine doldurur.

    //    Teslimat: İçini token'daki verilerle doldurduğu bu cüzdanı alır, HttpContext.User değişkenine atar
    //    ve arka tarafta çalışan Controller'ın veya SecuredOperation gibi Aspect'lerin önüne bırakır.
    public class SecuredOperation : MethodInterception //// SecuredOperation bir "Aspect"tir
                                                       //// (Yani metotların tepesine [SecuredOperation("admin")] şeklinde yazılan bir etikettir).
    {
        private string[] _roles;
        private IHttpContextAccessor _httpContextAccessor;
        //Business katmanı, API (Web) katmanını tanımaz ve HTTP isteklerinden haberi yoktur!
        //Bu servis, API'ye gelen o anki Web isteğini (HttpContext'i) alır, paketler ve sistemin Business katmanına kadar taşıyabilmeni sağlar.
        //_httpContextAccessor.HttpContext.User dediğimizde, tam olarak API'deki Controller'ın masasında duran
        //o cüzdana (ClaimsPrincipal) Business katmanından gizlice bakmış oluruz.

        // Metodun tepesine [SecuredOperation("admin,editor")] yazıldığında bu Constructor çalışır.
        public SecuredOperation(string roles)
        {
            // Gelen "admin,editor" metnini virgülden bölüp bir diziye (array) atarız. 
            // Artık _roles dizisinde kontrol edilecek yetkiler var.
            _roles = roles.Split(',');

            // DİKKAT: Aspect'ler (Attribute'lar) normal sınıflar gibi Dependency Injection (DI) ile Constructor'dan servis alamazlar!
            // Bu yüzden "ServiceTool" adındaki kendi yazdığımız aracı (Service Locator Pattern) kullanarak, 
            // .NET'in hafızasındaki (IoC Container) IHttpContextAccessor servisini zorla çekip alıyoruz.
            _httpContextAccessor = ServiceTool.ServiceProvider.GetService<IHttpContextAccessor>();
            //ServiceTool'un .NET'in IoC'sinden (IServiceProvider) veri çekmesinin sebebi;
            //IHttpContextAccessor'ın .NET'in öz malı olması ve projenin en kök deposunda yatmasıdır.
            //(Autofac override bir ıoc ve burada bu servis yok .net ıocsisinde)
        }

      
        protected override void OnBefore(IInvocation invocation)
        {
            // 1. API katmanından Business katmanına sızan "Cüzdan"ı alıyoruz.
            // Daha önce yazdığımız o harika "ClaimRoles()" extension metodunu kullanarak, 
            // o anki kullanıcının cüzdanındaki tüm rolleri bir liste olarak çekiyoruz.
            var roleClaims = _httpContextAccessor.HttpContext.User.ClaimRoles();

            // 2. Kontrol Döngüsü: Metodun istediği roller (_roles) içinde dönüyoruz.
            foreach (var role in _roles)
            {
                // Eğer kullanıcının cüzdanındaki roller (roleClaims), 
                // metodun istediği bu rolü içeriyorsa (Contains):
                if (roleClaims.Contains(role))
                {
                    // Yetki var! Hiçbir şey yapma ve metottan sessizce çık (return).
                    // Biz buradan çıkınca, sistem asıl Business metodunu (UrunEkle) çalıştırmaya devam edecektir.
                    return;
                }
            }

            // 3. Reddetme: Eğer yukarıdaki return hiç çalışmadıysa (kullanıcıda o rol yoksa), kod buraya düşer.
            // Hata fırlatıyoruz. Asıl Business metodu ASLA çalışmıyor, işlem kapıdan dönüyor.
            throw new Exception(Messages.AuthorizationDenied);
        }
    }
}
