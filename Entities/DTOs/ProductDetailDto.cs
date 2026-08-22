using Core;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs
{
    //Çıplak class kalmasın hepsi bir classı implemente etmeli - ıDTO yaratılmalı Ientity olamaz çünkü bu class bir tablea karşılık gelmiyo gelse IEntity 
    public class ProductDetailDto : IDto   //DTO -- data transformation object  
     // product classı dbde product tableını simüle ederken DTO lar ile kullanıcıya göstereceğimiz veriler için join vb. tablelar arası işlemmlerde kullanırız
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public short UnitsInStock { get; set; }

    }

    
}
