using Core.Utilities.Results;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ICategoryService
    {

        public IDataResult<List<Category>> GetAll(); //tüm kategorileri listele

        public IDataResult<Category> GetById(int categoryId ); //IDataResult çünkü result bir data dönüyo


    }
}
