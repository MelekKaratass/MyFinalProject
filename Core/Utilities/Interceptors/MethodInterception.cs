using Castle.DynamicProxy;

namespace Core.Utilities.Interceptors
{
    public abstract class MethodInterception : MethodInterceptionBaseAttribute
    {
        //invocation :business katmanında hangi metodun çalıştığını gösterir.
        //invocation: hangi metodun çalıştığını gösterir.   
        //OnBefore: metodun başında çalışacak kodlar için kullanılır.
        //OnAfter: metodun sonunda çalışacak kodlar için kullanılır.
        //OnException: metodun hata verdiği durumlarda çalışacak kodlar için kullanılır.
        //OnSuccess: metodun başarılı bir şekilde çalıştığı durumlarda çalışacak kodlar için kullanılır.
        //isSuccess: metodun başarılı bir şekilde çalışıp çalışmadığını kontrol etmek için kullanılır.
        //invocation.Proceed(): metodun çalışmasını sağlar.
        //throw: metodun hata verdiği durumlarda hatayı fırlatır.
        protected virtual void OnBefore(IInvocation invocation) { }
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
