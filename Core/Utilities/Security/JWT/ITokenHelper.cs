using Core.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Security.JWT
{
    public interface ITokenHelper //burası ileride jwt kullanmazsak diye oluşturduğumuz arayüz
    {
        AccessToken CreateToken(User user, List<OperationClaim> operationClaims); //Erişim tokeni oluştururken kullanıcının kim olduğu ve
    }                                                                            //hangi yetkilere sahip olduğu bilgisini kullanarak token üretiyoruz
}
