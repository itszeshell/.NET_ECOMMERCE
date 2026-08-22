using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfProductDal : EfEntityRepositoryBase<Product, NorthwindContext>, IProductDal
    //burada base inherit almamızın sebebi basedeki tüm methodları (ki bunlar tüm table işlemleri o yüzden customer için de geçerli mesela) miras almak için 
    //aynı zamanda ıproductdalı inherit almamız ise sadece product table ı için kullanılacak özel methodların tutulduğu yer = ıproductdal old. için onları miras almak için 

    {
        //ÖNCEKİ HALİ -Basee taşıdık 
        //public void Add(Product entity)
        //{
        //    using (NorthwindContext context= new NorthwindContext()) // using kullanımı IDisposable pattern olarak geçer
        //                                                             // garbage collectorun context kullanıldıktan (using bittikten) sonra direk silmesi için sistem performansı artsın diye kullandık direkt new diyebilirdik
        //    {
        //        var addedEntity = context.Entry(entity); // methoda verilen entity değişkenine karşılık gelen referansı yakala
        //        addedEntity.State = EntityState.Added;   // referansa karşlık gelen nesneyi tablea ekle
        //        context.SaveChanges();                   //dbdeki tablodaki değişiklikleri kaydet 
        //    }
        //}

        //public void Delete(Product entity)
        //{
        //    using (NorthwindContext context = new NorthwindContext()) 

        //    {
        //        var deletedEntity = context.Entry(entity);
        //        deletedEntity.State = EntityState.Deleted;  
        //        context.SaveChanges();                  
        //    }                        }

        //public Product Get(Expression<Func<Product, bool>> filter)
        //{
        //    using (NorthwindContext context = new NorthwindContext())
        //    {
        //        return context.Set<Product>().SingleOrDefault(filter); //dbdeki product tableına bağlan ve filter olarak verilmiş p.categoryId==1 olan satırları getir 
        //    }
        //}
        //public List<Product> GetAll(Expression<Func<Product, bool>> filter = null)
        //{
        //    using (NorthwindContext context = new NorthwindContext()) 

        //    {
        //        // ? ve : ternary operator
        //        // Eğer filter null ise (gönderilmemişse) Soru işaretinden (?) sonraki kısmı çalıştır.
        //        // Eğer filter null değilse(bir şart gönderilmişse) İki noktadan(:) sonraki kısmı çalıştır.
        //        return filter == null 
        //            ? context.Set<Product>().ToList() // burada ? işaretinden sonraki kısım aynı select * from products şeklinde çalışır outputu bir listeye yazdırır
        //            : context.Set<Product>().Where(filter).ToList(); // filter varsa örneğin GetAll(p => p.CategoryId == 1) gibi bir filtre yolladıysan, bu filter parametresi Where metodunun içine yerleşir ve : sonraki kısım çalışır 

        //        //BİLGİLENDİRMEEEE!!!!

        //        //Metodun imzasında yazdığın Expression<Func< T, bool>> yapısı sayesinde, 
        //        //    Entity Framework yazdığın bu C# lambda kodunu (örneğin p.CategoryId == 1) alır ve saf SQL sorgusuna çevirir (SELECT * FROM Products WHERE CategoryId = 1).
        //        //Bu sayede veritabanındaki binlerce veriyi önce belleğe çekip sonra ayıklamak yerine, filtreleme işlemini doğrudan veritabanı sunucusunda yapar.

        //    }
        //}

        //public void Update(Product entity)
        //{
        //    using (NorthwindContext context = new NorthwindContext()) 

        //    {
        //        var updatedEntity = context.Entry(entity);
        //        updatedEntity.State = EntityState.Modified;
        //        context.SaveChanges();
        //    }
        //}
        public List<ProductDetailDto> GetProductDetails()
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                var result = from p in context.Products
                             join c in context.Categories
                             on p.CategoryId equals c.CategoryId
                             select new ProductDetailDto
                             {
                                 ProductId = p.ProductId,
                                 ProductName = p.ProductName,
                                 CategoryName = c.CategoryName,
                                 UnitsInStock = p.UnitsInStock
                             };  // hangi kolonlar hangi tablodan gelsin ve seçilebilir kolonlar kolonlar için nesne ProductDetailsDto dan türetilsin orada tanımlı olanlardan 

                return result.ToList();
            }
        }
    }
}
