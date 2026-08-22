using Business.Abstract;
using Entities.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using System.Security.Claims;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller //Controller Dışarıdan gelen HTTP isteklerini (GET, POST, PUT vb.) karşılar, gerekli güvenlik kontrollerini yapar ve
                                             //arka plandaki iş kodlarına yönlendirir.
    {
        //Kullanıcı token ile işlem yapmak için sunucuya geldiğinde Süreç şöyle işler:

        //    1.Tarayıcı, isteğin içine token'ı koyar ve API'nin kapısını çalar.

        //    2.NET'in güvenlik duvarı kapıda bekler. Token'ı alır, imzasını doğrular, içini açar ve 
        //    3içindeki bilgileri(Claim'leri) bir Cüzdan (ClaimsPrincipal) nesnesine doldurur.

        //    4.NET bu cüzdanı alır ve o an isteği karşılayan Controller'ın masasına HttpContext.User adıyla bırakır.

        //    5 İşte bu andan itibaren Controller'ın görevi başlar. 
        //        Controller, önüne konan bu User cüzdanına bakarak "Bu işlemi kim istiyor?" sorusunun cevabını bulmalıdır
        //        .(bunu da bizim yazdığğımız principal ext methodları ile kolaylıkla yapar controllerda kod çöplüğü olmaz)


            // 1. DEPENDENCY INJECTION (Bağımlılık Enjeksiyonu) BÖLÜMÜ
            // Controller (Garson) arka planda veritabanı işlemlerini, şifre kırmayı veya token üretmeyi bilmez.
            // O sadece "Bu işleri yapabilen bir Servis'e" ihtiyaç duyar.
            // Burada IAuthService arayüzünü (interface) tanımlıyoruz.
            private IAuthService _authService;

            // Constructor (Yapıcı Metot): .NET projesi ayağa kalktığında bu Controller'ı oluştururken, 
            // içine IAuthService yeteneklerine sahip somut bir sınıf (AuthManager) enjekte eder.
            // Böylece Controller, servis katmanına sıkı sıkıya bağlanmamış (Loosely Coupled) olur.
            public AuthController(IAuthService authService)
            {
                _authService = authService;
            }

            // ========================================================================
            // 2. GİRİŞ YAPMA (LOGIN) UÇ NOKTASI
            // Dışarıdan "/api/auth/login" adresine gelen HTTP POST isteklerini burası karşılar.
            // ========================================================================
            [HttpPost("login")]
            public ActionResult Login(UserForLoginDto userForLoginDto)
            {
                // ADIM 1: KİMLİK KONTROLÜ
                // Kullanıcının gönderdiği DTO (Sadece Email ve Şifre taşıyan hafif paket) servise gönderilir.
                // Servis veritabanına bakar, şifreyi Hash ile karşılaştırır (VerifyPasswordHash metodu burada çalışır).
                var userToLogin = _authService.Login(userForLoginDto);

                // Eğer servis "Böyle bir kullanıcı yok" veya "Şifre yanlış" derse (Success == false),
                // HTTP 400 (Bad Request) koduyla birlikte hatayı kullanıcıya döndürüyoruz. İşlem burada kesilir.
                if (!userToLogin.Success)
                {
                    return BadRequest(userToLogin.Message);
                }

                // ADIM 2: TOKEN (FERMAN) ÜRETİMİ
                // Kullanıcı başarıyla doğrulandı (Şifre doğru). Şimdi ona sistemde dolaşabilmesi için JWT basmamız lazım.
                // Servisteki CreateAccessToken metoduna, doğrulanan kullanıcının verilerini gönderiyoruz.
                var result = _authService.CreateAccessToken(userToLogin.Data);

                // Eğer token başarıyla üretildiyse (Success == true), 
                // HTTP 200 (Ok) koduyla birlikte üretilen bu Token'ı kullanıcıya (Tarayıcıya/Mobil Uygulamaya) gönderiyoruz.
                if (result.Success)
                {
                    return Ok(result.Data);
                }

                // Beklenmedik bir hata olursa (Örn: Token üretilirken sunucu çöktü), hata mesajı döndür.
                return BadRequest(result.Message);
            }

            // ========================================================================
            // 3. KAYIT OLMA (REGISTER) UÇ NOKTASI
            // Dışarıdan "/api/auth/register" adresine gelen HTTP POST isteklerini burası karşılar.
            // ========================================================================
            [HttpPost("register")]
        //POSTMNDE bu endpointi yazarken  http://localhost:5026/api/auth/register urli kullandık 
        //.NET Core'da yönlendirme (routing) işlemleri yapılırken [Route("api/[controller]")] niteliği (attribute) çok akıllıca bir iş yapar:

                //api/ kısmı: Oraya elle "api" yazdığımız için URL'de sabit olarak görünür. Amacı, bu uygulamanın normal bir web sitesi sayfası değil, bir API olduğunu belirtmektir.

                //[controller] kısmı: Bu, .NET'e özel dinamik bir değişkendir. Gider sınıfın adına bakar (AuthController). Bu isimdeki "Controller" kelimesini otomatik olarak atar ve geriye kalan "Auth" kelimesini (URL standartları gereği küçük harfe çevirerek) buraya yerleştirir.

                //register kısmı: Metodun üzerine yazdığınız[HttpPost("register")] parametresinden gelir.

        public ActionResult Register(UserForRegisterDto userForRegisterDto)
            {
                // ADIM 1: MÜKERRER KAYIT KONTROLÜ
                // Önce servise soruyoruz: "Sisteme kayıt olmaya çalışan bu Email adresi daha önce alınmış mı?"
                var userExists = _authService.UserExists(userForRegisterDto.Email);

                // Eğer sistemde kayıtlıysa (Success == false), kayıt işlemini reddet ve HTTP 400 dön.
                if (!userExists.Success)
                {
                    return BadRequest(userExists.Message);
                }

                // ADIM 2: KULLANICIYI VERİTABANINA KAYDETME
                // Kullanıcı daha önce yok. Gönderdiği DTO'yu (İsim, Soyisim, Email) ve Şifreyi servise gönderiyoruz.
                // Servis arka planda (CreatePasswordHash metodu ile) şifreyi Hash ve Salt'a çevirip DB'ye kaydeder.
                var registerResult = _authService.Register(userForRegisterDto, userForRegisterDto.Password);

                // ADIM 3: OTOMATİK GİRİŞ (TOKEN VERME)
                // Kullanıcı başarıyla veritabanına kaydedildi. "Kayıt oldun, şimdi git login ekranından tekrar gir" demek 
                // kötü bir kullanıcı deneyimidir. Bu yüzden kayıt olan kullanıcıya anında bir Token basıyoruz.
                var result = _authService.CreateAccessToken(registerResult.Data);

                // Token başarıyla üretildiyse (Success == true), HTTP 200 ile Token'ı teslim et.
                // Artık kullanıcı kayıt olduğu saniyeden itibaren sistemde yetkili olarak dolaşabilir.
                if (result.Success)
                {
                    return Ok(result.Data);
                }

                // İşlem sırasında hata çıkarsa HTTP 400 dön.
                return BadRequest(result.Message);
            }
        }
    }
