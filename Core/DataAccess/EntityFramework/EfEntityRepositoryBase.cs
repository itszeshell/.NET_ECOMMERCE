using Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Core.DataAccess.EntityFramework
{
    public class EfEntityRepositoryBase<TEntity, TContext> : IEntityRepository<TEntity> //bu base sayesinde dbde yeni bir table eklense dahi onun için ekstra farklı parametre alacak olan fonk ayrı ayrı yazmak gerekmeyecek 
                                                                                        // product tableı için de custormer tableı işlemleri için de bu base kullanılacak hem product parametre hem custormer parametre alabilecek
                                                                                        // hem de hangi dbden gelirse gelsin onu da parametre alabilecek onu da hardcoded yazmak gerekmmeyecek context olarak 
         where TEntity : class, IEntity, new()
         where TContext : DbContext, new() //dbcontext ef ye ait bir class bizim yazdığımız değil ama db tipinde bir parametre olması için bunu inherit etmemiz lazım 
    {
        public void Add(TEntity entity)
        {
            using (TContext context = new TContext()) // using kullanımı IDisposable pattern olarak geçer
                                                                      // garbage collectorun context kullanıldıktan (using bittikten) sonra direk silmesi için sistem performansı artsın diye kullandık direkt new diyebilirdik
            {
                var addedEntity = context.Entry(entity); // methoda verilen entity değişkenine karşılık gelen referansı yakala
                addedEntity.State = EntityState.Added;   // referansa karşlık gelen nesneyi tablea ekle
                context.SaveChanges();                   //dbdeki tablodaki değişiklikleri kaydet 
            }
        }

        public void Delete(TEntity entity)
        {
            using (TContext context = new TContext())

            {
                var deletedEntity = context.Entry(entity);
                deletedEntity.State = EntityState.Deleted;
                context.SaveChanges();
            }
        }

        public TEntity Get(Expression<Func<TEntity, bool>> filter)
        {
            using (TContext context = new TContext())
            {
                return context.Set<TEntity>().SingleOrDefault(filter); //dbdeki product tableına bağlan ve filter olarak verilmiş p.categoryId==1 olan satırları getir 
            }
        }
        public List<TEntity> GetAll(Expression<Func<TEntity, bool>> filter = null)
        {
            using (TContext context = new TContext())

            {
                // ? ve : ternary operator
                // Eğer filter null ise (gönderilmemişse) Soru işaretinden (?) sonraki kısmı çalıştır.
                // Eğer filter null değilse(bir şart gönderilmişse) İki noktadan(:) sonraki kısmı çalıştır.
                return filter == null
                    ? context.Set<TEntity>().ToList() // burada ? işaretinden sonraki kısım aynı select * from products şeklinde çalışır outputu bir listeye yazdırır
                    : context.Set<TEntity>().Where(filter).ToList(); // filter varsa örneğin GetAll(p => p.CategoryId == 1) gibi bir filtre yolladıysan, bu filter parametresi Where metodunun içine yerleşir ve : sonraki kısım çalışır 

                //BİLGİLENDİRMEEEE!!!!

                //Metodun imzasında yazdığın Expression<Func< T, bool>> yapısı sayesinde, 
                //    Entity Framework yazdığın bu C# lambda kodunu (örneğin p.CategoryId == 1) alır ve saf SQL sorgusuna çevirir (SELECT * FROM Products WHERE CategoryId = 1).
                //Bu sayede veritabanındaki binlerce veriyi önce belleğe çekip sonra ayıklamak yerine, filtreleme işlemini doğrudan veritabanı sunucusunda yapar.

            }
        }

        public void Update(TEntity entity)
        {
            using (TContext context = new TContext())

            {
                var updatedEntity = context.Entry(entity);
                updatedEntity.State = EntityState.Modified;
                context.SaveChanges();
            }
        }
    }
}
