using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text;

namespace Core.Utilities.Security.Hashing
{
    public class HashingHelper //hasheleme geri döndürüemez bir değer üretir encyption ise doğru anahtar ile decipher edilebilir  
    {

        public static void CreatePasswordHash  //kullanıcı ilk defa şifre olştururken 
            (string password, out byte[] passwordHash, out byte[] passwordSalt) // Return anahtar kelimesi ile geriye sadece tek bir değer dönebilir.C#'ta bir metot return ile sadece tek bir nesne dönebilir.
                                                                                // Eğer out kullanmasaydık, hem Hash hem Salt değerini dönebilmek için yapay bir sınıf (class) veya yapı (struct) oluşturmak zorunda kalacaktık
                                                                                // Ama senin bir metottan birden fazla değer/çıktı alman gerekiyorsa, işte oradaout parametresi kullanılır
                                                                                // Metodun içinde, metot sonlanmadan (yani return satırına gelmeden) önce out olarak tanımlanan değişkene mutlaka bir değer atamak zorundasın.
        {                                                                        //return: Metodun ana çıktısıdır (Asıl işlev). out: Metodun yan çıktısıdır(Ekstra bilgi / değer taşımak için kullanılır).
            using (var hmac = new System.Security.Cryptography.HMACSHA512()) //HMACSHA512 bir class oluşturuyo salt ve hast içeren o yüzden newledik ve () ekledik
            {
                passwordSalt = hmac.Key; //biz burda sha512 algoritmasının her newlendiğinde oluşturduğu "key" değerini salt olarak kullandık ama opsiyonel olarak salt  tanımlanabilir  
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password)); // hmac classına password verip hashlemesi içim ComputeHash methoduna passwordu byte tipinde verdik

            }

        }
        public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt) //kullanıcı kayıtlı şifresi ile sisteme tekrar giriş yaparken 
        {
            using (var hmac = new System.Security.Cryptography.HMACSHA512(passwordSalt)) //Kullanıcı kayıt olurken ona özel, rastgele bir (passwordSalt) üretmiştik.
                                                                                         //Geçen sefer kullandığım anahtar (tuz) buydu. Motoru bu anahtara göre ayarla.

            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));  // salt vererek ayarladığımız alg motoru  login için gelen şifreyi öğütür ve yeni bir hash çıkartır.(ComputedHash)

                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != passwordHash[i]){ //Dbdeki register olunmuş şifre hashi ile login için kullanıcının girdiği yeni şifre hashi karşılaştırılr. 

                    return false;
                }
            }
            return true;
        }
       
        }
    }
}
