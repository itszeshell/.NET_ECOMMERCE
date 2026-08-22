using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Results
{
    public class SuccessResult :Result 
    {
        public SuccessResult(string message) : base(true,message) //base = result classı

        //businessta SuccessResult methodu kullanıldığı yer  message parametresi verildiyse o zaman base = result clasına git oradaki iki parametreli olan cosntructor çalıştır
        // Ama ikinci parametre olarak benim verdiğim base(true,message) daki true kısmını kullan resullttaki constda ve bu değerleri getterlara ata 
                //"Bu işlem sonucunda; Result sınıfından miras alan, Success değeri otomatik olarak true set edilmiş,
                //Message değeri ise Business'tan gelmiş olan canlı bir SuccessResult nesnesi oluşur.
        {

        }

        public SuccessResult():base(true) // business katmanından parametre olarak message gelmezse o zaman bu çalışır 
        {

        }
    }
}
