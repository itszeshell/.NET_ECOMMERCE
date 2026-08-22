using Microsoft.Win32;

namespace Core.Entities
{
    public interface IDto
    {
        //DTO, senin o anki işlem(Login, Register, Listeleme vb.) için ihtiyaç duyduğun verileri taşıyan,
        //    tamamen o işe özel tasarlanmış, iş mantığı içermeyen, 
        //    sisteme giren ve çıkan verileri dbden izole eden T
        //    eknik olarak sadece property'lerden (özelliklerden) oluşan, 
        //    içinde hiçbir metot veya iş mantığı (business logic) barındırmayan "aptal" ve sade bir sınıftır.
    }
}