using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Results
{
    public class ErrorDataResult<T>:DataResult<T>
    {
        public ErrorDataResult(T data, string message) : base(data, false, message) //base dataresult  data orada tanımlı getter olarak 
        {

        }

        public ErrorDataResult(T data) : base(data, false)
        {

        }

        public ErrorDataResult(string message) : base(default, false, message) //default  T ne ise onu döner 
        {

        }

        public ErrorDataResult() : base(default, false)
        {

        }
    }
}
