using Castle.DynamicProxy;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Interceptors
{
    public abstract class MethodInterception : MethodInterceptionBaseAttribute
    //methodInterception business katmanında çalışabilecek bir attribute olmasını sağlamak için ona sen bir attributesun dememiz lazım -
    //-  MethodInterceptionBaseAttribute interit alarak attribute olarak çaışma özelliği kazanır
    {
        protected virtual void OnBefore(IInvocation invocation) { } //invocation =mthod demek -- bizim kullandığımız bussiness method (add mesela )
       //virtual methodlar senin onu ezmeni (içini doldurmnaı) bekleyen methodlar
       //Aspectler yazıp o aspectin(örn ürün geçerliliğini validation yapan aspect) nerede çalışmasını (validation hangi methodun başında mı sonunda mı vs) istiyorsak
       //karşılık gelen virtualı doldurarak ezeriz (bunla interface gibiler biraz asıl çalışan aspect kodu ayrıca yazılır aynı virtuale hem valid hem log aspecti ile exebiliriz bu sayede )
        protected virtual void OnAfter(IInvocation invocation) { }
        protected virtual void OnException(IInvocation invocation, System.Exception e) { }
        protected virtual void OnSuccess(IInvocation invocation) { }
        public override void Intercept(IInvocation invocation)
        {
            var isSuccess = true;
            OnBefore(invocation);
            try
            {
                invocation.Proceed();
            }
            catch (Exception e)
            {
                isSuccess = false;
                OnException(invocation, e);
                throw;
            }
            finally
            {
                if (isSuccess)
                {
                    OnSuccess(invocation);
                }
            }
            OnAfter(invocation);
        }
    }
}
