using Business.Concrete;
using Business.Abstract;
using DataAccess.Abstract;
using DataAccess.Concrete.InMemory;
using System;
using DataAccess.Concrete.EntityFramework;



// Eski versiyon --> ProductManager productManager = new ProductManager(new InMemoryProductDal());  // ProductManager methodu içine bir değişken isityor IProductDal cisinden olması lazım o yüzden
// InMemeoryProductDal da IproductDal interfacesinin çocuğu olduğu için onu verebiliyoruz.
//Bellekte Yer Açma: Önce hafızadaki sahte ürün listesi (InMemoryProductDal) yaratılır.
//Bu liste, iş kurallarını yönetecek olan ProductManager'ın eline "Al bununla çalış" diye teslim edilir.
//ProductManager'ın içine bu nesneyi newleyerek gönderme işlemine Constructor Injection denir.
//ProductManager kendi içinde new yapmadığı için, yarın bir gün parantez içine new SqlProductDal() yazarak tüm sistemi tek hamlede Sql Server'a bağlayabilirsin.  

//foreach (var product in productManager.GetAll()) //Bu metot çağrıldığında, ProductManager kendi içindeki kuralları işletir
//                                                              //(örneğin: "Kullanıcının yetkisi var mı?" gibi iş kodları) ve ardından
//                                                              //parantez içinde ona verdiğin InMemoryProductDal nesnesinin GetAll() metodunu tetikler.
//                                                         //InMemoryProductDal.GetAll() ne yapar? memorydeki global _products listesini
//                                                         //(yani 5 tane ürünü) List<Product> tipinde geri döndürür.
//{
//    Console.WriteLine(product.ProductName);
//}


// bunu da yaptık ve dbye bağladık  -- Yeni versiyon -->
//ProducTest();

//CategoryTest();

//static void ProductTest1()
//{
//    ProductManager productManager = new ProductManager(new EfProductDal());

//    foreach (var product in productManager.GetByUnitPrice(50, 100))
//    {
//        Console.WriteLine(product.ProductName);
//    }
//}



static void CategoryTest()
{
    CategoryManager categoryManager = new CategoryManager(new EfCategoryDal()); // buurada newlerken ıcategorydal tipinde bir parametre isityor hangi
                                                                                // bizde inmemory ve entity framework  ile erişilen dbleri var meselaaa
                                                                                // new EfCategoryDal ile ICategoryDal şablonuna uyan bir nesne yaratıyoruz bu veritabanına plugin olacak nesne
    foreach (var category in categoryManager.GetAll().Data)
    {
        Console.WriteLine(category.CategoryName);
    }
}

ProductTest2();

static void ProductTest2()
{
    ProductManager productManager = new ProductManager(new EfProductDal(),new CategoryManager(new EfCategoryDal()));

    //foreach (var product in productManager.GetProductDetails())
    //{
    //    Console.WriteLine(product.ProductName + " /" + product.CategoryName);
    //}

    var result = productManager.GetProductDetails();

    if (result.Success)
    {
        foreach (var product in result.Data)
        {
            Console.WriteLine(product.ProductName + " /" + product.CategoryName);
        }
    }

    else
    {
        Console.WriteLine(result.Message);
    }
}

