using Core.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Core.CrossCuttingConcerns.Caching
{
    public interface ICacheManager
    {
        T Get<T>(string key); //Bu generic list gibi generic bir method tanımı T
                              //T return tipi (void ,Idataresult gibi) cacheden gelecek veri tipi her şey olabilir çünkü list ya da tek eleman vs
                              // Get<T> de method ismi ve parametre olarak cache verisini tutan key i vericez her cache verisi uniqe key ile tutuluyo
       //Generic method Kullanımı --> Veriyi çekerken tipini belirtirsiniz
        //User activeUser = cacheService.Get<User>("user_123");
        //int hitCount = cacheService.Get<int>("page_hits");

        object Get(string key);
        //Geleneksel method  kullanım T Get<T> ile aynı işlemi yapnak için  
        // Veri object olarak gelir, kullanabilmek için (User) şeklinde CAST etmeniz ZORUNLUDUR.
        //User activeUser = (User)cacheService.Get("user_123");
        //int hitCount = (int)cacheService.Get("page_hits");


        void Add(string key, object value, int duration); //Object tüm veri tiplerini tutar  --Cache veri ekleme methodu

        bool IsAdd(string key); //Çekmek istenen veri cachede var mı kontrolu yapmak için method 
                                //Eğer yoksa dbden getirilir 
        void RemoveByPattern(string Pattern); //Cache keyinde belli bir pattern içerenleri silmek için örneğin key içinde get geçen cacheleri siler

    }
}
