using Autofac;
using Autofac.Core;
using Autofac.Extensions.DependencyInjection;
using Business.Abstract;
using Business.Concrete;
using Business.DependencyResolvers.Autofac;
using Core.DependencyResolvers;
using Core.Utilities.IoC;
using Core.Utilities.Security.Encryption;
using Core.Utilities.Security.JWT;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Core.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddControllers();

//AOP
//Autofac,Ninject,CastleWindsor ,StructureMap,LightInject,DryInject - IoC container
//AOP

//BU KISIM BUSİNESS TA AUTOFAC KISMINDA AYNISI YAPILDI -- O YÜZDEN COMMENT 

//builder.Services.AddSingleton<IProductService, ProductManager>(); //ıoc conf -- bana arka planda bir nesne referansı(bellekte newlenmiş alan) oluştur
//.NET, arka planda birisi senden IProductService isterse, git ona new ProductManager() oluşturup teslim et.
//builder.Services.AddSingleton<IProductDal, EfProductDal>();       //-- Eğer IProductDal isterse, git new EfProductDal() oluşturup ver.
// AddSingleton olarak kaydedersen, .NET Core'a şu emri vermiş olursun:
// AddSingleton yapısı 
//"Bu apiyi çalıştırdığımda , bu sınıftan sadece bir tane nesne üret (newle) ve onu belleğe koy.
//Uygulama açık olduğu sürece (günlerce, haftalarca), API'ye 1 milyon kişi bile istek atsa, herkese aynı nesneyi dönüp dur.
//Kimse için sıfırdan yeni bir nesne üretme.

//ÖNEMLİ!!
//Eğer bir sınıfın içinde dinamik bir veri (state / durum) tutulmuyorsa, yani o sınıf sadece metotlardan ibaretse ve stateless (durumsuz) ise Singleton kullan
//ProductManager sınıfı içinde sadece iş kodları (if-else kontrolleri) ve _productDal.GetAll() gibi metot çağrıları var.
//Sınıfın kendi içinde kullanıcıya özel bir veri saklanmıyor. O yüzden ek bir tane productmanager nesnesi  üretilir, herkes ortaklaşa o metotları kullanır.

//AddScoped
// builder.Services.AddScoped<IProductDal, EfProductDal>(); //-- Eğer IProductDal isterse, git  her gelen isstekte defasında new EfProductDal() oluşturup ver.
// DataAccess katmanı (EF Core) arka planda DbContext kullanacağı ve veritabanı bağlantısının her istekte açılıp kapanması gerektiği için Scoped tercih edilir:
//Tarayıcıdan API'ye gelen her HTTP isteğinde sıfırdan bir nesne üretilir. O istek bitip tarayıcıya cevap dönülünce nesne imha edilir.

//AddTransit en kısa ömürlü kullanımı olan 
//"Bu interface veya sınıf kodun içinde her nerede, kaç defa istenirse istensin, hiçbirini birbiriyle eşleştirme. " +
//Her çağrılışta (her talepte) gözünün yaşına bakma, sıfırdan yepyeni, gıcır gıcır bir nesne üret (newle) ve ver."

//Katmanlı mimari projeni yazarken kafanda hiçbir soru işareti kalmaması için sektörel şablon şudur:

//Veri Tabanı Bağlantıları(DbContext): Kesinlikle Scoped. Çünkü bir istek içinde veritabanına 5 kere uğrayacaksan, her seferinde yeni bir SQL bağlantısı açılmaz (Transient olmaz).
//Ortak bir bağlantı kullanılır (Scoped), istek bitince(ya da tarayıcı kapatılınca) o bağlantı güvenle kapatılır.

//İş Katmanları (Business Managers - ProductManager vb.): Kesinlikle Singleton(veya projenin yapısına göre Scoped).
//İçlerinde veri tutmadıkları, sadece metot çalıştırdıkları için tek bir tanesi tüm uygulamaya yeter.

//Araçlar ve Güvenlik Sınıfları (Token Üreticiler, Şifreleyiciler, Loglayıcılar): Kesinlikle Transient.
//Anlık çalışır, işini yapar ve bellekte hiç yer kaplamadan anında yok olurlar.


builder.Services.AddOpenApi();
//alttakı kod satırı ile autofacı wepapimize ekledik .nete kendi ıoc cont değil de benim kurduğum autofac olanı kullan diyoruz ıoc cont olarak 
builder.Host.UseServiceProviderFactory(services => new AutofacServiceProviderFactory()).ConfigureContainer<ContainerBuilder>(builder => { builder.RegisterModule(new AutofacBusinessModule()); });

// Configuration yerine builder.Configuration
var tokenOptions = builder.Configuration.GetSection("TokenOptions").Get<TokenOptions>();

// services yerine builder.Services
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidIssuer = tokenOptions.Issuer,
            ValidAudience = tokenOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = SecurityKeyHelper.CreateSecurityKey(tokenOptions.SecurityKey)
        };
    });
// builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();  --> bu satırı coremodule dependencyresolvera taşıdık
//ServiceTool.Create(builder.Services); --> bu satırı tek bir servis için yazmıştık bunu çoklu kullanmak için ServiceCollectionExtensionsa taşıdık coreda

builder.Services.AddDependencyResolvers( new ICoreModule[] { new CoreModule() , new CacheModule()}); //Core katmanına eklediğimiz .net servisleri build etmek için 
//Burada newlememizin sebebi bu program.cs çalıştğında servis daha ayağa kalkmadığı için coremoduleler yok
//o yüzden onları newleyip yaratıp daha sonra servisleri projeye injecte etmek için içindeki load methodunu çalışır duruma gelir

//new ICoreModule[] { ... }: Neden tek bir nesne değil de bir dizi (array) içine alıyoruz?
//Çünkü bu extension metot (AddDependencyResolvers), projenin gelecekte büyüyebileceği düşünülerek tasarlanmış.
//İleride proje coreunda bulunan cross cutting concernler için kulllanılacak servisler de a(ynı mantıkta bu arraye ICoreModule int inherit ederek )eklennir
        //builder.Services.AddDependencyResolvers(new ICoreModule[]
        //{
        //    new CoreModule(),
        //    new SecurityModule(),
        //    new CachingModule()
        //});

var app = builder.Build(); 
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
