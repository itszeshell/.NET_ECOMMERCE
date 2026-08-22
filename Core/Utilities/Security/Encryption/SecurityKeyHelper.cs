using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace Core.Utilities.Security.Encryption
{
    public class SecurityKeyHelper 
        //Bu helper appsetting.jsondaki securitykey stringini  .Net in signing alg için kullanabileceği  byte dizi tabanı Symmetric bir keye dönüştürüyo 
    {
        //Eğer appsettings.json'a yazdığı anahtar zayıfsa saldırgan kırabilir ve keyi tespit ederse onu kullandığı noktada sunucuya gelen hashler hash'ler birebir eşleşir.
        //Saldırgan Payload'u "Role": "Admin" olarak değiştirir, bulduğu anahtarla yeni ve tamamen geçerli bir imza üretir.
        //Senin sunucuna bu sahte token'ı gönderdiğinde, sunucun anahtarlar eşleştiği için bunu geçerli bir Admin token'ı sanır.
        public static SecurityKey CreateSecurityKey(string securityKey)//CreateSecuritKey  bizim toolumuz bu bir method olacak param olarak securityKey alacak
        {
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey)); //bu public ortamda tarayıcda falan görünecek bizim key değerimiz Tarayıcıya, kullanıcıya veya araya giren herhangi birine asla gönderilmez.
                                                                                  //Doğru anahtar olmadan üretilen her imza, sunucuya geldiğinde "sahte" olarak işaretlenir.

            //simetrik anahtar yapısında Ortada tek bir "Gizli Anahtar" (Secret Key) vardır. Token bu anahtarla imzalanır ve yine sadece bu anahtarla doğrulanır.
            //(kullanıcıyı login yapan sistem ile ürünleri listeleyen sistem aynı projenin içindeyse), simetrik şifreleme en iyisidir. 
        }
    }
}
//Kötü niyetli bir kişi token'ı ele geçirdiğinde Payload'u (içindeki bilgileri) ve Header'ı (kullanılan algoritmayı, örneğin HMAC-SHA256) görebilir.
//Ancak bizim sunucumuza gelen isteğin gerçek kullanıcıdan olup olmadığını verify etmek için kulanıcıdan gelen imzadaki hash değerini
//payloadı değiştirip tekrar göndermeden önce salgırgan birebir aynısını yaratmak için SecretKey bilgisine ihtiyacı var
