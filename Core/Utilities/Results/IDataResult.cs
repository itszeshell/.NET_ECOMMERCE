using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Results
{
    public interface IDataResult<T> : IResult // IResult implementasyonu message ve işlem başarı bilgisini implemente etmek için kullanndık
                                              // tekrar yazmadık ama görünmez olarak onlar da eklendi  (Interfacee interface implemantasyonu)
    {
        T Data { get; } //Iresultun döndürdüklerine ek olarak bunu da döndürecek IDataResult 
    }

        //Bu paketin(IDataResult) yapısı şöyledir:

        //.Success: İşlem başarılı mı? (bool)

        //.Message: Gelen mesaj ne? (string)

        //.Data: Esas gitmek istediğimiz, veri tabanından gelen ham veri!(List<Category>)
}
