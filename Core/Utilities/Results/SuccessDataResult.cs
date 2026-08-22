using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Results
{
    public class SuccessDataResult<T>:DataResult<T>
    {
        public SuccessDataResult(T data ,string message):base (data ,true,message) //base dataresult  data orada tanımlı getter olarak 
        {
            
        }

        public SuccessDataResult(T data ) : base (data,true)
        {
            
        }

        public SuccessDataResult(string message):base(default,true,message) //default  T ne ise onu döner 
        {
            
        }

        public SuccessDataResult():base(default,true)
        {
            
        }

    }
}
