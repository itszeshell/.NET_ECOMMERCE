using Business.Abstract;
using Core.Entities;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class CategoryManager : ICategoryService
    {
        ICategoryDal _categoryDal; //bir veritabanı nesnesidir. Ama "isteğe göre şekil alabilen", ucu açık bir veritabanı nesnesidir.
                                   // Sınıf ilk çağrıldığında (Constructor metodu çalıştığında) dışarıdan hangisi gönderilirse, bu değişken o nesneye dönüşecek
        //Buradaki _categoryDal, veritabanına sorgu atabilen GetAll() metoduna sahip bir kod mekanizmasıdır.
        //Biz bu değişkeni veri depolamak için değil; onun üzerinden veritabanına emir göndermek, yani metot çağırmak için kullanıyoruz.
        //Kısacası; o bir veri saklama kutusu değil, tetikleyici bir buton görevi görür.
        public CategoryManager(ICategoryDal categoryDal) //bu method data access katmanına bağımlı ama zayıf bağımlı çünkü ıcategorydal parametre alıyo (istediğin veri tabanı erişim concrete olarak kullanılabilir demek)
                                                         //bu _categoryDal değişkeni sayesinde categorymanager  kendi methodlarında ICategoryDalın ethodları +  implemente ettiği tüm IEntityRepositoryde tanımlı methodları çağırabiliyor 
                                                         // örneğin GetById() methodu categorymanagerın methodu ama içinde çağırdığımız Get() ICategoryDalın implemente ettiği IEntityRepositoryde tanımlı delegeli method
        {
            _categoryDal = categoryDal; 
        }


        public IDataResult<List<Category>> GetAll() // buradaki getall()  Tamamen iş mantığı(Business Rules) yürütmektir.CategoryManager sınıfına aittir.
                                       //Örnek Sorumluluğu: Veritabanına gitmeden önce veya sonra kontroller yapar.

        {
            //"Benim kendi içimdeki GetAll metodum çalışınca, sen git veri katmanındaki (ICategoryDal türündeki) nesnenin GetAll metodunu çalıştır"
            return new SuccessDataResult<List<Category>>(_categoryDal.GetAll()); 

            //Buradaki getall() Veri katmanındaki (Data Access) sınıfa (örneğin EfCategoryDal sınıfına) aittir.
            //Görevi: Sadece ve sadece veritabanına ham sorgu atmaktır.
            //Örnek Sorumluluğu: İş kurallarıyla hiç ilgilenmez. Tek işi SQL veya kullandığın ORM(Entity Framework vb.) üzerinden veritabanına bağlanıp,
            //SELECT* FROM Categories sorgusunu çalıştırıp ham veriyi çekip getirmektir.

            // --eğer yukarıda ICategoryDal _categorydal nesnesini oluşturmasaydık veritabanı nesnesini burada new ile vertabanı sınıfına bağımlı bir şekilde oluşturmak zorudndaydık 
            // 1. İş kodları buraya yazılırdı...

            //// 2. Veritabanı sınıfını metodun içinde MECBUREN kendimiz üretiyoruz (new'liyoruz):
            //EfCategoryDal categoryDal = new EfCategoryDal();

            //// 3. Ürettiğimiz bu nesne üzerinden veri katmanındaki GetAll'u çağırıyoruz:
            //return categoryDal.GetAll();
        }

        public IDataResult<Category> GetById(int categoryId)
        {
            return new SuccessDataResult<Category>(_categoryDal.Get(c => c.CategoryId == categoryId));

        }

        
    }
}
