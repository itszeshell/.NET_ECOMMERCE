using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Security.JWT
{
    public class TokenOptions //Bu class webapimizdeki appsetting.json a yazdığımız verileri bir nesne halinde tutup kullanmak için oluşturduğumuz mapping sınfı
                              // her bir prop = appsettings.json daki parametre
    {
        public string Audience { get; set; }
        public string Issuer { get; set; }
        public int AccessTokenExpiration { get; set; }
        public string SecurityKey { get; set; }
    }
}
