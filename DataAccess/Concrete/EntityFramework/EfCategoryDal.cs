using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfCategoryDal : EfEntityRepositoryBase<Category, NorthwindContext> , ICategoryDal
    //burada base inherit almamızın sebebi basedeki tüm methodları (ki bunlar tüm table işlemleri o yüzden customer için de geçerli mesela) miras almak için 
    //aynı zamanda ıcategorydal inherit almamız ise sadece category table ı için kullanılacak özel methodların(sql sorgu) tutulduğu yer = ıcategory old. için onları miras almak için 

    {

    }
}
