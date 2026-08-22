using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Core.Extensions
{
    public static class ClaimExtensions
    {
        //ICollections interfacei List<T> nin atasıdır ICollection abstract sınıfıdır Listin de ona benzer ve
        //T generic listteki gibi burada nesne Claim nesnesi tutar burada claim kullanıcı bilgileri ad soyad mail ve yetkiler olabilir (gizli olmayan bilgiler)
        
        //Claim Nedir 


        
        
        public static void AddEmail(this ICollection<Claim> claims, string email) //this kısmı extend etmek için kullanılır ICollention da claim de .nete ait 
                                                                                  //burada ICollection<Claim> arayüzünü (interface) genişletiyoruz.
                                                                                  //Yani tek bir kimlik bilgisine (Claim) değil, kimlik bilgilerini tutan listeye/torbaya
                                                                                  //(Collection) yeni bir eleman ekleme yeteneği kazandırıyoruz. 
        {                                                                               // string email de bu eklenen methodun parametresi 
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, email)); //Add methodu ICollections a ait bir method biz onu AddEmail methodunun sub methodu olarak kulanıyoruz
                
        }

        public static void AddName(this ICollection<Claim> claims, string name) //Claim nesneleri key value çiftinden oluşuyor parametre olarak value yu
                                                                                //AddName adlı bizim eklediğimiz custom methoda veriyoruz
        {
            claims.Add(new Claim(ClaimTypes.Name, name)); //Icollenctionsa ait add methodu ile Bu name valuesunu ve  onu tutacak ClaimType
        }

        public static void AddNameIdentifier(this ICollection<Claim> claims, string nameIdentifier) 
        {
            claims.Add(new Claim(ClaimTypes.NameIdentifier, nameIdentifier));//Key (ClaimTypes.NameIdentifier): .NET yapısında "Bu bilgi kullanıcının tekil ID bilgisidir" anlamına gelen standart anahtardır. 
                                                                             //Value da parametre olarak gelen nameIdentifier 
        }

        public static void AddRoles(this ICollection<Claim> claims, string[] roles) //ICollection listesi string ,array vs her şeyi param alabilir
                                                                                    //önemli olan claim olması 
        {

            roles.ToList().ForEach(role => claims.Add(new Claim(ClaimTypes.Role, role))); //Kullanıcının kaç tane rolü varsa, o kadar sayıda yepyeni Claim nesnesi üretilir.

            //Birinci dönüşte: Key = ClaimTypes.Role, Value = "Admin" olan bir Claim yaratılır.

            //İkinci dönüşte: Key = ClaimTypes.Role, Value = "User" olan başka bir Claim yaratılır.

            //Döngü her çalıştığında, üretilen o anki rol nesnesini ana ICollection torbamızın içine atar.
            
                //Neden rolleri "Admin, User" şeklinde tek bir satırda(tek bir Claim'de) virgülle ayırıp yazmıyoruz da her biri için ayrı ayrı Claim üretiyoruz?
                //  Çünkü.NET'in güvenlik mekanizması (API'lerin tepesine yazdığın[Authorize(Roles = "Admin")] etiketi), token'ı okurken virgülle ayrılmış metinleri parçalamakla uğraşmaz. Torbanın içine elini atar ve tek tek üzerlerinde Role yazan satırları arar.
        }
    }
}
