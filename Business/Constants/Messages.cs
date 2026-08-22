using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Constants
{
    public static class Messages // sabit mesaj içeriği od için sadece fix mesajları burda tutacağımız için newlemek gerekmesin diye --> static class
    {
        public static string ProductAdded = "Ürün eklendi"; //değişken ismi public kullanıma açk olduğu için büyük harfle başlar 

        public static string ProductNameInvalid = "Ürün ismi geçersiz";

        public static string MaintenanceTime = "Sistem bakımda";

        public static string ProductListed = "Ürünler Listelendi";

        public static string ProductCountOfCategoryError = " Bir kategoride  max 10 ürün olabilir";

        public static string ProductNameAlreadyExists =  "Aynı isimde zaten başka bir ürün bulunmakta ";
        public static string CategoryLimitExceed = "Category miktarında limit aşıldı ";
        public static string AuthorizationDenied = "Yetkisiz erişim reddedildi.";
        public static string UserRegistered = "Kullanıcı kaydı yapıldı";

        public static string UserNotFound = "Kullanıcı bulunamadı";
        public static string PasswordError = "Yanlış şifre";

        public static string SuccessfulLogin = "Giriş başarılı";
        public static string UserAlreadyExists = "Bu kullanıcı sistemde zaten kayıtlı";
        public static string AccessTokenCreated = "Kullanıcı bilgileri doğru, erişim tokeni yaratıldı";
    }
}
