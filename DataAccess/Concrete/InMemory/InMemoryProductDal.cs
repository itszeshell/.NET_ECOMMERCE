using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DataAccess.Concrete.InMemory
{
    // In memorydeki (bellek) veri(product) erişim kodlarını yazdğımız yer burası 
    public class InMemoryProductDal : IProductDal // IProductDal implementasyonu burası (usinge eklenir ve IPRoductDal içindeki methodlar buraya gelir )
    {
        List<Product> _products; // 1. KUTU (Değişken) BURADA OLUŞTURULDU
                                // class içinde ama methodların dışında değişken tanımlamak = global değişken " _ " ile başlayarak isimlendiririlir
        public InMemoryProductDal() // class isimi = method ismi constructor method 
                                    // Burası simülasyon için oluşturduğumuz ürünler sanki bir mongoDB ,oracle,Postgresten geliyo gibi düşün
        {
            //ÖNEMLİ 
            // Başına "List<Product>" yazarak yeni bir YEREL değişken tanımlamış olurduk:
            //List<Product> localProducts = new List<Product>() { ... };
            // localProducts metot bittiği an yok olurdu! Globaldeki _products ise boş (null) kalırdı.

            _products = new List<Product>() // 2. VERİ (Nesne) BURADA OLUŞTURULDU VE KUTUYA KONDU:
                                            // "new List<Product>()" diyerek hafızada (Heap) yeni bir liste oluşturduk.
                                            // Eşittir (=) işareti ile bu listeyi yukarıdaki global "_products" kutusunu açıyor, içine verileri dolduruyor.
            {
                new Product{ProductId=1,CategoryId=1,ProductName="Bardak",UnitPrice=15,UnitsInStock=15}, // yeni bir liste içinde yeni nesneler oluşturduk 
                new Product{ProductId=2,CategoryId=1,ProductName="Kamera",UnitPrice=500,UnitsInStock=3},
                new Product{ProductId=3,CategoryId=2,ProductName="Telefon",UnitPrice=1500,UnitsInStock=2},
                new Product{ProductId=4,CategoryId=2,ProductName="Klavye",UnitPrice=150,UnitsInStock=65},
                new Product{ProductId=5,CategoryId=2,ProductName="Fare",UnitPrice=85,UnitsInStock=1}
            };
        }
        public void Add(Product product)
        {
            _products.Add(product);
        }

        public void Delete(Product product)
        {
            //_products.Remove(product); -- bu şekilde direkt remove product diyerek memorydekini silemeyiz bu, kullanıcından gelen product değişkenine ait yeni referansı siler
            //                           -- biz memorydeki listede karşılık gelen aynı id ye sahit _product içindeki değişkene(ürüne) ait referansı silmek istiyoruz
        

            
            Product productToDelete;
            //// Product productToDelete= new Product();  -- boşuna belleği yorar newlemek referans adresi yaratmaya gerek yok 


            //LİNQ --  kullanmadan nasıl silerdik dbden

            //foreach (var p in _products)
            //{
            //    if (product.ProductId==p.ProductId)
            //    {
            //        productToDelete = p;
            //    }

            // }

            //LİNQ ile -- Language Integrated Query
            // p = Lambda 
            // SingleOrDefault = tek bir ürünü bulmakiçin kullanılır 
            productToDelete = _products.SingleOrDefault(p => product.ProductId == p.ProductId); // productu tek tek dolaşmak için kullanılan fonksiyon 
                                                                                                // SingleOrDefault(p=>product.ProductId==p.ProductId );
                                                                                                // her p ( random isimlendirme) için p nin product idsi benim silmek istediğim productın product idsine eşit mi 
                                                                                                // bu fonksiyon yukarıdaki LİNQ siz foreachi yapıyo 
            _products.Remove(productToDelete);
        }

        public Product Get(Expression<Func<Product, bool>> filter)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAll() //burada bir liste göstermesi lazım void olamaz ve return etmeli method
        {
            return _products;
        }

        public List<Product> GetAll(Expression<Func<Product, bool>> filter = null)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAllByCategory(int categoryId)
        {
            return _products.Where(p => p.CategoryId == categoryId).ToList();
            // where  --> içindeki şarta uyan bütün elemanları yeni bir liste haline getirip onu döndürür 
            //where ( p => p.CategoryId == categoryId && ... ) diye uzatabiliyoruz koşulları 
        }

        public List<ProductDetailDto> GetProductDetails()
        {
            throw new NotImplementedException();
        }

        public void Update(Product product)
        {
            // gönderdiğim ürün = kullanıcının güncellediği=  product 
            // dbde karşılık gelen ürün = productToUpdate (p  ile bulduğumuz ) = veri kaynağındaki kayot 
            Product productToUpdate = _products.SingleOrDefault(p => product.ProductId == p.ProductId);  // gönderdiğim ürün idsinde sahip olan ürünü listede (dbdekilerde) bul 
                                                                                                         // productToUpdate değişkenine listede bulduğun (product a denk olan )ürüne ait olan referansa eşitle (pointle)
                                                                                                         
            productToUpdate.ProductName= product.ProductName; // productToUpdate değişkenine ait referanstaki ürünün ProductName özelliğini
                                                              // kullanıcıdan methoda verilen product nesnesinin güncel ProductNamei ile değiştir 
            productToUpdate.CategoryId= product.CategoryId;
        }



    }
}
