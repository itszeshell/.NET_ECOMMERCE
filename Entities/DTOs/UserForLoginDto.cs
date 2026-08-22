using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs
{
    public class UserForLoginDto : IDto //Login işlemi nesnesinde user entitysinden kullandığımız proplar
                                        //(user entitysi daha fazla prop bulunduruyor biz sadece email ve password alanlarını loginde kullanıyoruz onları paketledik )
                                        //bunu login işlemleri ile ilgili operasyonlarda kullanırız  (efuser dal join işemleri gibi )
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
