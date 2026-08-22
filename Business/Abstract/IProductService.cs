using Core.Utilities.Results;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    // business entities i kullanıyo aynı zamanda data access i çağrıyo bu yüzden
    // dependency olarak business layerına hem entitiesi hem data accessi ekliyoruz onları kullanabilmek için 
    public interface IProductService
    {
        IDataResult<List<Product>> GetAll(); //List<Product> GetAll(); hem bunu döndürücek + olarak işlem mesajı da döndürebilecek artık GetALL() 

        IDataResult<List<Product>> GetAllByCategoryId(int id); // List<Product> GetAllByCategoryId(int id); eski hali ( veri return eden method  )
        IDataResult<List<Product>> GetByUnitPrice(decimal min,decimal max);
        IDataResult<List<ProductDetailDto>> GetProductDetails();

        IResult Add(Product product); //Product Add(Product product); eski hali (void method )

        IDataResult<Product> GetById(int ProductId);

        IResult Update(Product product);
    }
}
