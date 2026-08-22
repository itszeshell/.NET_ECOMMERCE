using Azure;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Core.Utilities.Security.JWT
{
    public class AccessToken  //Erişim tokeni içinde bir jwt tokenı (ya da başka bir tip token) ve kullanım sürsini içerir 
    {
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
    }


    //Token paket yapısı 

   //A) Sunucudan -> Tarayıcıya(Login olunca dönen yanıt) :
        //Genellikle HTTP Response Body(Gövdesi) içinde bir JSON objesi olarak döner.

        //Token: eyJhbGciOi... (uzun token string'i)

        //Expiration: 2026-07-03T14:30:00Z (Kullanım süresi bitiş tarihi)


        
    
  //B) Tarayıcıdan -> Sunucuya(Yetki gerektiren bir istek atarken) :
        //Tarayıcı bu token'ı alır ve HTTP Request'in Header(Başlık) kısmına ekler.Body'de gitmez.

        //Header Adı: Authorization

        //Değeri: Bearer eyJhbGciOi... (token'ın kendisi)
        //(Not: "Bearer", İngilizce "Taşıyıcı" demektir.Sunucuya "Bu yetki belgesini taşıyan kişi benim" mesajını verir.)
}
