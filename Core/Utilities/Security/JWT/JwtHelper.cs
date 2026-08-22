using Core.Entities.Concrete;
using Core.Extensions;
using Core.Utilities.Security.Encryption;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SqlServer.Server;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.PortableExecutable;
using System.Runtime.Intrinsics.Arm;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Core.Utilities.Security.JWT
{
    public class JwtHelper : ITokenHelper //JWT token yapsı  = Header (Algoritma bilgisi), Payload (Kullanıcı ID'si, Rolü, E-postası gibi bilgiler) ve Signature (Mühür).
    {
        public IConfiguration Configuration { get; } //Bu Iconf interfaaci direkt .Net içerisinde bulunan WEBapi deki appsettings.json fileını okumamızı  sağlayan int 
        private TokenOptions _tokenOptions; //appstting.jsondan maplediğimiz token options bilgilerini tutan sınıf nesnesi
        private DateTime _accessTokenExpiration;
        public JwtHelper(IConfiguration configuration)
        {
            Configuration = configuration;
            _tokenOptions = Configuration.GetSection("TokenOptions").Get<TokenOptions>(); //Conf classındaki GetSection ile WEBAPİ mizdeki appsettings.jsona gömülü olan "Token options" fieldlarını çekip
                                                                                          //onları kendi oluşturduğumuz tokenoptions parameteeleri nesne classındaki aynı isimli proplara atıyoruz ve
                                                                                          //bu classın içinde bu tokenoptions nesnesini kullanmak için onu _tokenoptions global variableına atıyoruz
                                                                                        

        }
        public AccessToken CreateToken(User user, List<OperationClaim> operationClaims) //AccesToken (bizimki jwt şuamlık ) oluşturuken hangi user ve hangi kullanım/erşim yetkileri varsa ona göre token oluşturuyo 
        {
            _accessTokenExpiration = DateTime.Now.AddMinutes(_tokenOptions.AccessTokenExpiration);
            var securityKey = SecurityKeyHelper.CreateSecurityKey(_tokenOptions.SecurityKey); //bizim appsettings.jsonda yazan string securitykey bilgisini alıp onu bir byte dizisi olan key haline getiriyo ve onu securityKey varabile oarak atıyo
            var signingCredentials = SigningCredentialsHelper.CreateSigningCredentials(securityKey); //burada cliente gidecek paketin ve aynı imza ile gelecek paketlerin üzerindeki mühür(imza) oluşturulur . 
                                                                                                     // bu imza paketi( Algoritma ve key), veriyi "çözmek" (decrypt) için değil,
                                                                                                     // token'ın sunucudan çıktıktan sonra bize dönmeden önce yolda değiştirilip değiştirilmediğini doğrulamak (verify/validate) için kullanılır.
            var jwt = CreateJwtSecurityToken(_tokenOptions, user, signingCredentials, operationClaims); //bu token nesnesini oluşturur
            var jwtSecurityTokenHandler = new JwtSecurityTokenHandler(); //Bu da .net classı imza içermeyen token nesnesini oluşturur.(token sepeti)
            var token = jwtSecurityTokenHandler.WriteToken(jwt); //TOKEN BURADA ÜRETİLİR 
            //WriteToken metodunu çağırdığında, .NET'in içindeki fabrika çalışmaya başlar ve şu işlemleri milisaniyeler içinde sırasıyla yapar:

                    //Header'ı Üretir: Sepetteki signingCredentials bilgisine bakar.
                    //"Hımm, SHA-512 kullanılacakmış" der ve buna uygun JSON formatında bir Header oluşturup bunu Base64Url formatına çevirir.
                    //(Örn: eyJhbGciOiJIUzUxMi...)

                    //Payload'u Üretir: Sepetteki claims listesini (isim, rol vs.) alır. Bunları JSON formatına sokar ve yine Base64Url formatına çevirir.
                    //(Örn: eyJuYW1lIjoiWmVo...)

                    //Mühürleme(İmza Hesaplama): Şimdi.NET'in elinde iki metin vardır. Bunların arasına bir nokta koyar (Header.Payload).
                    //Sonra sepette bekleyen Gizli Anahtarı (Security Key) alır. Bu üçlüyü kullanarak o karmaşık SHA-512 hash'ini(imzayı) hesaplar.

                    //Birleştirme: Hesapladığı bu imzayı da Base64Url formatına çevirir ve en sona ekler.

                    //Ve sana sonuç olarak Header.Payload.Signature şeklinde birleşmiş, tek parça bir string(metin) verir.

            return new AccessToken  //En son token içeriğine bir de kullanım bitiş süresi ekleyip kapsüllüyoruz ve HTTP ile gönderime hazırhale geliyo 
            {
                Token = token,
                Expiration = _accessTokenExpiration
            };

        }

        public JwtSecurityToken CreateJwtSecurityToken //Sunucu; Algoritma bilgisi (Header) + Senin bilgilerin claim(Payload) + Mühür (Signature) üçlüsünü birleştirip
                                                       //tek bir uzun metin (JWT) haline getirir ve tokenize tarayıcıya yollar.
            (TokenOptions tokenOptions, User user,
            SigningCredentials signingCredentials, List<OperationClaim> operationClaims)  //token oluşturma methodu  içine apideki tokenn bilgileri ,hangi user için olduğu ,
                                                                                          //key+onu çözmek için kkullanması gerekn alg bilgisi(singingcre) ve userın yetkileri(claims) içine koyuyoruz
        {
            //--Token payloadı içeriği---
            //Token'ın Header ve Payload kısımları şifrelenmez (encrypted), sadece Base64Url formatında kodlanır (encoded).
            //JWT'nin Payload kısmına asla şifre, kredi kartı numarası, TC Kimlik No gibi hassas veriler konulmaz.  (http bodysinde gider token kullanıcıya token iç)
            //Sadece UserID, Email, Rol gibi kimlik tespiti ve yetkilendirme için gereken, okunmasında sakınca olmayan temel bilgiler konulur.
            var jwt = new JwtSecurityToken(  //.NET burada new hiçbir imzalama, şifreleme veya metne çevirme işlemi yapmaz.
                                             //(tokenize etmez)Sadece jwt nesnesini  hazırlar ve alanları doldurur(imza dışındaki alanları doldurur imzay token variableı)
                issuer: tokenOptions.Issuer,
                audience: tokenOptions.Audience,
                expires: _accessTokenExpiration,
                notBefore: DateTime.Now, 
                claims: SetClaims(user, operationClaims), //SetClaims metodundan dönen Claim listesi direkt olarak token'ın içine gömülür.(tken paketiinin payloadı)
                signingCredentials: signingCredentials
            );
            return jwt;
            //Kullanım (Tarayıcı Tarafı): Tarayıcı bu token'ı alır ve kaydeder (genelde LocalStorage veya Cookie'de).
            //Tarayıcı, Payload içindeki bilgileri (claim vs)(adını, rolünü) okuyabilir (çünkü sadece Base64 ile encode edilmiştir, şifrelenmemiştir).

            //Doğrulama(Yeniden İstek Atma): Kullanıcı  "Profilimi Gör" butonuna bastığında, tarayıcı bu JWT'yi isteğin tepesine (Authorization Header) koyar ve suunucumuza gönderir.

            // Tarayıcı token'ı sunucuya geri gönderdiğinde, token üç parçadan oluşur: Header.Payload.Signature

                    //Sunucu şu adımları izler:

                    //Gelen token'ı noktalardan (.) ikiye böler. Elinde sadece Header ve Payload kısmını tutar.

                    //Kendi kasasındaki Gizli Anahtarını(Security Key) çıkarır.

                    //Elindeki bu üç malzemeyi(Header metni(), Payload metni(payload içinde claim role:Admin vs bululnan kısım) ve Gizli Anahtar) alır ve JWT oluştururken kullandığı matematiksel fonksiyona(örneğin HMAC - SHA256) sokar.

                    //Bu fonksiyon yepyeni bir imza(hash) üretir.

                    //Sunucunun kullandığı formül tam olarak şudur:
                    //HMACSHA256(base64UrlEncode(Header) + "." + base64UrlEncode(Payload), GizliAnahtar)

            //Eğer hesapladığı imza, token'ın altındaki imzayla eşleşiyorsa "Tamam, bu token benden çıkmış ve yolda kimse içindeki yazıyı değiştirmemiş" der ve sana profili gösterir.
        }

        //Güvenlik Mantığı: Sistemin güvenliği, verinin gizlenmesine değil, değiştirilememesine (integrity) dayanır.
        //Payload'da tek bir harf bile değişse, sunucunun oluşturduğu yeni imza ile token'ın altındaki imza eşleşmez ve token reddedilir.

        //İletişim Akışı: Sunucu login'de token'ı tarayıcıya yollar.
        //Tarayıcı, yetki gerektiren her istekte token'ı HTTP Authorization: Bearer <token> başlığı (header) içine koyarak sunucuya geri gönderir.

        private IEnumerable<Claim> SetClaims(User user, List<OperationClaim> operationClaims)
        //Kullanıcı bilgilerini (ID, Email, Roller) JWT'nin Payload (orta) kısmına eklenmek üzere standart .NET Claim nesnelerine dönüştürüyoruz.
        //Buraya şifre gibi hassas veriler KESİNLİKLE konmaz, çünkü tarayıcıda herkes okuyabilir.
        {
            //bir kullanıcıya ait tek bir parça bilgiyi(anahtar - değer çiftini) temsil eden standart bir .NET sınıfıdır.
            //Bir Claim nesnesi oluştururken genellikle iki parametre veririz:

                //Type(Tür / Anahtar): Bu bilginin ne olduğunu söyler(Örn: İsim, Doğum Tarihi, Rol, Email).
                //Value(Değer): Bu bilginin karşılığını söyler(Örn: "Zehra", "1999", "Admin", "zehra@test.com").

            var claims = new List<Claim>(); //: var claims  = List<Claim> nesnesini işaret eden (tutan) bir değişkendir. 
            claims.AddNameIdentifier(user.Id.ToString()); //Burada AddNameIdentifier --> key  stringe çevrilen userID si ise --> value
                                                          //(bunun confu caliamextensionsta yaptık )
            claims.AddEmail(user.Email); 
            claims.AddName($"{user.FirstName} {user.LastName}");
            claims.AddRoles(operationClaims.Select(c => c.Name).ToArray()); //Dbden gelen veriyle dolan operationClaims nesnesinden sadece
                                                                            //name kolonuna karşılkık gelenleri topla arraye at

            //        Buradaki  tek satırlık AddRoles kodu çalışıp da içindeki ForEach döngüsü bittiğinde, arka planda(RAM'de) oluşan 
            //        o claims listesinin içinin görünümü tam olarak şu hale gelir:

            //        [0] Type: "NameIdentifier", Value: "15"

            //        [1] Type: "Email", Value: "zehra@test.com"

            //        [2] Type: "Name", Value: "Zehra ..."

            //        [3] Type: "Role", Value: "Admin"(Birinci Rol Satırı)

            //        [4] Type: "Role", Value: "Moderator"(İkinci Rol Satırı)

            //        [5] Type: "Role", Value: "User"(Üçüncü Rol Satırı)

            //        Özetle: Biz SetClaims içinde komutu sadece bir kere veririz. Ancak uzantı(extension) metodumuzun içindeki o.ForEach döngüsü sayesinde, kullanıcının veritabanında kaç tane rolü varsa torbanın içine o kadar fazla Role Claim nesnesi(satırı) eklenmiş olur.
            return claims;
        }
    }
}
