using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Security.Encryption
{
    public class SigningCredentialsHelper //. Metodun Amacı: "Mühür Setini Hazırlamak"
                                          //CreateSigningCredentials metodu, aslında .NET'in token oluşturucu sınıfına ( JwtSecurityTokenHandler) şunu söyler: 
                                          //"Al, bu senin mühür(imza) oluşturma takımın. İçinde gizli anahtarım (SecurityKey) ve kullanacağın damga makinesinin modeli (Algoritma) var."
    {
        public static SigningCredentials CreateSigningCredentials(SecurityKey securityKey) //Signing credential = zarfın üzerindeki mühür gibidir
                                                                                           //kullanıcıya göndereceğim token'ı CreatSigningCred methoduna vereceğim parametre olan byte formatındaki securitykey i  kullanarak
                                                                                           //ve HMAC-SHA256 (veya benzeri) algoritmasını kullanarak imzala"(üstüne mühür vur ) talimatını veren bir konfigürasyon nesnesidir.
        {
            return new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512Signature); //parametre olarak gelen o saf securityKey'i alıyoruz, yanına hangi algoritma kullanılacağı talimatını ekliyoruz
                                                                                                //ve bu ikisini SigningCredentials adındaki bir nesnenin (kutunun) içine koyup o nesneyi (newlediğimiz) return ediyoruz.
                                                                                                //Token imzalanırken bu kombinasyon kullanılıp imzalanıp (mühürlenip) öyle kullanıcıya gönderielecek .
            //SecurityAlgorithms.HmacSha512Signature nasıl çalışı


            //    .NET, token'ın Header ve Payload kısmını alır.
            //    Sonra securityKey'i alır.
            //    Bu ikisini alır ve devasa bir matematiksel kıyma makinesi olan SHA - 512'nin içine atar (HMAC yöntemiyle).
            //    Sonuç olarak çok uzun ve kırılması SHA - 256'ya göre daha zor bir hash (imza) elde eder.


        }
    }
        //.NET'in JwtSecurityToken üreten sınıfı sadece securityKey'i tek başına kabul etmez.
        //O sınıf der ki: "Bana sadece anahtarı (yüzüğü) verme. Ben bununla ne yapacağımı bilemem. 
        //Bana bu anahtarla birlikte hangi algoritmayı (HmacSha512, HmacSha256, Rsa vb.) kullanmam gerektiğini de 
        //söyleyen standart bir paket (SigningCredentials) ver.
}
