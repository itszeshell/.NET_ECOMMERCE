using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Core.DataAccess
{   // Bir base ouşturduk 
    // Her zaman interfacei public yapmayı unutma
    public interface IEntityRepository<T> where T : class,IEntity,new() //Generic constraints --> generic olarak üretilmiş bir interface T ile her değişkeni alabilir product değişkeni de int değişkeni de alır ama biz kısıtlamak istiyoruz 
                                                                        // Alabileceği değişkenler sadece bizim oluşturdğumuz prdocut gibi CLASS (REFERANS TİP) olan öğeler olması için T:class şeklinde yaparak int vb. almasını engelleriz 
                                                                        // T:class,IEntity dersek de SADECE class yani referans tip değişken alır ve bu class IEntity classından nesne ya da IEntity implemente eden (product gibi) bir class nesnesi olabilir 
                                                                        // Ama IEntity bir interface(abstract)yani nesne classı değil (new ile türetilemez)kısıtlamaları T:class,IEntity,new() ekleriz
                                                                        // yani bu classın methodları sadece IEntity implemente eden newlenebilir olan nesne classlarını değişken olrak alabilsin diye kısıtladık 

        //where T : struct: Tür bağımsızı bir değer tipi olmalıdır.
        //where T : class: Tür bağımsızı bir referans tipi olmalıdır.
        //where T : new(): Tür bağımsızı parametresiz bir kurucuya sahip olmalıdır.
        //where T : <base class>: Tür bağımsızı belirtilen temel sınıf olmalı veya ondan türemelidir.
        //where T : <interface>: Tür bağımsızı belirtilen arayüzü uygulamalıdır.
    {

        //List<T> GetAllByCategory(int categoryId); // bunun yerine aşağıdaki gibi bir kullanım ile ister product ister category interfacinde olsun kullanırız 
        List<T> GetAll(Expression<Func<T,bool>> filter=null); // tüm datayı getirir neleri listelemek istiyorsak örneğin bankadaki tüm hesapları listele
                                                              // filter= null filtreleme zorunu değil demek
                                                              // bu expression yapısı delege olarak geçer 
        T Get(Expression<Func<T, bool>> filter); // get all tmamamını listeler  get ise seçilen bir tanesinin detayını görüntülemek için 
                                                 // burada filter zorunlu seçim yaptığımız için hangisi seçili olan itemin detayını görmek istiyoruz onu belirler

        
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
