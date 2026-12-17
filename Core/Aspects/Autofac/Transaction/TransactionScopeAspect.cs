using Castle.DynamicProxy;
using Core.Utilities.Interceptors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Core.Aspects.Autofac.Transaction
{
    public class TransactionScopeAspect : MethodInterception
    {
        public override void Intercept(IInvocation invocation)
        {
            //incovation: Metodun kendisi. invocation.Proceed() ile metodun kendisini çalıştırıyoruz. invocation.ReturnValue ile metodun döndürdüğü değeri alıyoruz. invocation.Arguments ile metodun parametrelerini alıyoruz. invocation.Method ile metodun kendisini alıyoruz. invocation.TargetType ile metodun ait olduğu sınıfı alıyoruz.
            //TransactionScope: Bir metodun içinde birden fazla işlem yapılacaksa ve bu işlemlerden herhangi biri başarısız olursa diğer işlemler de geri alınır. Bu sayede veri bütünlüğü sağlanır. Örneğin bir ürün eklenirken stoktan düşülmesi gerekiyor. Eğer stoktan düşme işlemi başarısız olursa ürün ekleme işlemi de geri alınır. Bu sayede veri bütünlüğü sağlanır.
            using (TransactionScope transactionScope = new TransactionScope())
            {
                try
                {
                    invocation.Proceed();
                    transactionScope.Complete();
                }
                catch (System.Exception e)
                {
                    transactionScope.Dispose();
                    throw;
                }
            }
        }
    }
}
