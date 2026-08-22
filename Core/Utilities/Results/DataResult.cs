using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Core.Utilities.Results
{
    public class DataResult<T> : Result, IDataResult<T>
    {
        public DataResult(T data , bool success, string message) : base (success,message) // result(base)e default gönderilecekler businesstan 
                                                   
        {
            //  result classında this  kullanıyoruz o yüzden 2.const dan  success direkt geliyo değişken tanımlamıyoruz burada
            //this zinciri sadece ait olduğu sınıfın içinde geçerlidir, Result sınıfında olan bitenler aşağıdaki Data özelliğini(Property) bağlamaz.


            // base(success, message) dediğin an, bilgisayar yukarıdaki Result sınıfına zıplar.
            // Result sınıfı kendi içindeki this döngüsünü tamamlar, Success ve Message alanlarını doldurur ve işini bitirip aşağıya geri döner.
            //Result sınıfının Data özelliğinden haberi bile olmadığı için, aşağıya döndüğünde Data = data; kodunu senin el yazısıyla yazmış olman gerekir.
            Data = data; 
        }

        public DataResult(T data,bool success) :base (success)
        {
            Data = data; 
        }

        public T Data {  get; set; }


    }
}
