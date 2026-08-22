using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.Arm;
using System.Text;

namespace Core.Utilities.Results
{
    public class Result : IResult
    {
        // Get proplar normalde değer atanamz set edilemez Ancak bu değerlerin en başta, nesne doğarken(RAM'e çıkarken) bir kez doldurulması gerekir.
        // C# kurallarına göre, set blokları olmayan property'lere veri atayabileceğimiz tek yer Constructor (Yapıcı Metot) metotlarıdır.

        public Result(bool success, string message ) : this (success)  // this görünce ilk , bu sınıfın içindeki tek parametreli constructor çalışır ve Success = success; satırı sayesinde nesnenin Success özelliğine true değerini yazar.
                                                                       //Tek parametreli yerle işi bitince geri döner ve nihayet 2 parametreli constructor'ın içine girerek (parametre birisi diğer const getirilen  true değeri diğeri managerdan gelen mesaj )Message = message; satırını çalıştırır.
                                                                      
        {
            Message = message;  //Burada Result methoduna verilen parametreleri buradaki classtaki proplar olan Mesaagea atadık
        }

        public Result(bool success)
        {
            Success = success;
        }

        //SuccesResult ya da ErrorResult dışında bir üst katman olarak (IResulttan sonra )Result sınıfı olmasının önemi 
        //Result sınıfı diyor ki:"Siz property'leri ve get bloklarını sadece bir kez benim içime yazın. Benden miras (inheritance) alın, kod tekrarından kurtulun."
        public bool Success { get; } //Sınıfın içindeki özelliklerin (Properties) sadece get; olarak tanımlanması, bu özelliklerin "Read-Only" (Sadece Okunabilir) olduğu anlamına gelir.
                                     //Yani bu nesne bir kere yaratıldıktan sonra, projenin başka hiçbir yerinde result.Success = false; diyerek bu değeri kimse kafasına göre değiştiremez.

        public string Message { get; }
    }
}
