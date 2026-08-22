using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.DTOs
{
    public class UserForRegisterDto : IDto // Sisteme kayıt olmak isteyen bir kullanıcının db nesnesi bunu joinlerde kullanıyoruz business katmanı vs için ()
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
