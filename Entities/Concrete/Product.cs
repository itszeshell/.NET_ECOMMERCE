using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    // entitiesdeki Concrete classlar birer veritabanı tabnlosuna karşılık geliyor products tablosu 
    public class Product:  IEntity // bu classa diğer katmanlar da erişip kullanabilmesi için punlic yaptık 
                        // default olarak internal olurdu ona da sadece enttites katmanı erişebilrdi kendi içinde bulunduğu proje yani 
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string ProductName { get; set; }
        public short UnitsInStock { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
