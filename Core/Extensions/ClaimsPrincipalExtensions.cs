using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Core.Extensions
{
    public static class ClaimsPrincipalExtensions //Bu class bizim gönderdiğimiz token için değil kullanıcıdan işlem yapmak
                                                  //için gelen tokendeki claimsleri okumak içim
    {
         //.NET dünyasında kimlik doğrulama hiyerarşik bir yapıdadır:

         //   Claim(Kimlik Satırı) : Daha önce konuştuğumuz gibi, tek bir bilgidir. (Örn: "İsim = Zehra", "Rol = Admin"). Bu, kimlik kartının üzerindeki tek bir yazıdır.

         //   ClaimsIdentity(Kimlik Kartı): İlgili Claim nesnelerini içinde toplayan gruptur.Bu, Ehliyetinin veya Pasaportunun kendisidir. (Bir insanın hem ehliyeti hem pasaportu olabilir).

         //   ClaimsPrincipal(Kullanıcının Kendisi) : İçinde birden fazla ClaimsIdentity(Kimlik kartı) barındırabilen en üst düzey nesnedir.Bu, cüzdanı taşıyan Kişinin ta kendisidir.

         //   Kullanıcı, tarayıcıdan senin API'ne içinde JWT olan bir istek attığında .NET arka planda şu mükemmel işi yapar:

         //   Token'ın mührünü (imzasını) doğrular.

         //   Token'ın ortasındaki Payload'u okur.

         //   Oradaki verilerden Claim nesneleri üretir.

         //   Bunları bir ClaimsIdentity içine koyar.

         //   Son olarak bu kimliği bir ClaimsPrincipal nesnesine giydirir ve bunu API'deki HttpContext.User değişkenine atar.

             //   Yani sen Controller'da User yazdığında, aslında o an istek atan kişinin ClaimsPrincipal nesnesine ulaşıyorsun demektir!


        //jwtden gelen claim infolarını okumak için claimsprincipalı extend ederiz 
        public static List<string> Claims(this ClaimsPrincipal claimsPrincipal, string claimType) 
        {
            var result = claimsPrincipal?.FindAll(claimType)?.Select(x => x.Value).ToList(); //Burada claimprincipal içinde istenen Claimtype da keye sahip tüm claimtype keylerini bul ve onlara
                                                                                             //karşıllık gelen vaalue değerleri bir listeye koy adını da result de ve bunu return et 
            //?=null olabilir demek  
            return result;
        }

        public static List<string> ClaimRoles(this ClaimsPrincipal claimsPrincipal) //bu sadece tokende gelen claimslerdeki role keyine sahip olan claimlerin valuellarını liste olarak döndür
        {
            return claimsPrincipal?.Claims(ClaimTypes.Role);
        }
    }
}
