using Core.Entities; // IEntity nereden geldiğini spesifik olarak belirlemek için using kullanılmalı
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    // entitiesdeki Concrete classlar birer veritabanı tabnlosuna karşılık geliyor category tablosu 
    public class Category : IEntity
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

    }
}
