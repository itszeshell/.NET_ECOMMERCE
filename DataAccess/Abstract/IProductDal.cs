using Core.DataAccess;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Intrinsics.X86;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;


// veri erişim katmanı için tek veri kaynağı bile olsa bir şablon belirlemek ileriye dönük lazım o yüzden ilk interface oluştur bu katmanda !!!

namespace DataAccess.Abstract
{
    // Data access entities layerını kullanıyor oradaki verillerde işlem yapıyor o yüzden
    // dependency olarak enttitesi ekliyoruz bu layerda onları kullanabilmek için 
    public interface IProductDal : IEntityRepository<Product>  
     // I interface olduğunu
     // aradaki isim hangi entity/tabloya denk geldiğini
     // Dal ya da dao(java genelde )ise hangi katmana ait olduğunu anlatır  - data access layer 
     //public olmalı bu da
    {
        //Bir projeyi diğerine referans olarak eklemek(Project Reference)"Bir klasörün içindeki kodları, başka bir klasördeki kodlar için görünür
        //ve kullanılabilir hale getirmek" --tek yönlü bir bağımlılık (dependency) bağı kurarsın

        //Referans eklemek; Data Access katmanına, Product sınıfının şeklini, şemalarını, içindeki Id, Name, gibi property'leri (özellikleri) öğretmektir.
        //Referans eklemek, projeleri mantıklı parçalara bölüp (temiz kod prensibi) birbirleriyle güvenli bir şekilde konuşturma yöntemidir.

        //Eğer bu kopyalama ve referans ilişkisi olmasaydı, Data Access projesi çalışmaya başladığı an 
        // veritabanından çektiği verileri map edecek(eleyecek) Product sınıfını fiziksel olarak bulamaz ve uygulama çökerdi.

        //Data Access -> Entities'i görebilir (Referans aldı).
        //Ama sakın Entities->Data Access'i referans almasın.
        //Eğer Entities katmanına gidip oradan da Data Access'i ref eklersen, .NET derleyicisi sonsuz döngüye girer:
        //"DataAccess'i derlemek için Entities lazım, Entities'i derlemek için DataAccess lazım, ben hangisinden başlayacağım?" der ve projeyi asla derlemez.


        // interface methodları her zaman default publictir (interface default değil)


        //BURADAKİLER CATEGORY İNTERFACINDE DE OLDUĞU İÇİN HEPSİNİ IENTİTYREPOSİTORYDE TOPLARIZ --- GENERİC LİST DESIGN PATTERN OLARAK ----
        //  IProductDal : IEntityRepository<Product>  bunun olmasını sağladı 

        //List<Product> GetAll();  -- burada entities i katmanını referans olarak eklediğimiz için product nesnesini tanıyor artık 
        //                         -- void değil list tipinde bu method değer dönüyor çünkü bir işlem yaptırmıyoruz aynı zamanda veri de döndürmesini istiyoruz 

        //void Add(Product product);
        //void Update(Product product);
        //void Delete(Product product);

        //List<Product> GetAllByCategory(int categoryId);



        List<ProductDetailDto> GetProductDetails(); // bu method neden tüm product customer için IEntity kullansak da base olarak product için özel yazdığımız bu method 
                                                    //sadece IproductDal implemente eden classlarda kullanılabilir EfProductDal ya da InMemoryProductDal gibi 
    }
}
