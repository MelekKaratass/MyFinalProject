using Castle.DynamicProxy;
using Core.CrossCuttingConcerns.Caching;
using Core.Utilities.Interceptors;
using Core.Utilities.IoC;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Aspects.Autofac.Caching
{
    public class CacheAspect : MethodInterception
    {//Aspect: Bir metodun öncesinde veya sonrasında çalışacak kodları yazmak için kullanılır. Bizim sistemimizde Aspectler, metodların öncesinde veya sonrasında çalışacak kodları yazmak için kullanılır. Biz CacheAspect'i metodun öncesinde çalışacak kodları yazmak için kullanıyoruz. CacheAspect, metodun öncesinde cache kontrolü yapar. Eğer cache'de varsa cache'den döner. Eğer cache'de yoksa metod çalışır ve sonucu cache'e ekler.
        private int _duration;
        private ICacheManager _cacheManager;

        public CacheAspect(int duration = 60)
        {
            _duration = duration;
            _cacheManager = ServiceTool.ServiceProvider.GetService<ICacheManager>();
        }


        //Metodun öncesinde çalışacak kodları yazmak için Intercept metodunu override ediyoruz. Intercept metodunun içinde cache kontrolü yapıyoruz. Eğer cache'de varsa cache'den döner. Eğer cache'de yoksa metod çalışır ve sonucu cache'e ekler.
        public override void Intercept(IInvocation invocation)
        {
            //reflection 
            var methodName = string.Format($"{invocation.Method.ReflectedType.FullName}.{invocation.Method.Name}");
            //linq
            //?? işareti varsa soldakini yoksa sağdakini alır. 
            var arguments = invocation.Arguments.ToList();
            var key = $"{methodName}({string.Join(",", arguments.Select(x => x?.ToString() ?? "<Null>"))})";
            if (_cacheManager.IsAdd(key))
            {
                invocation.ReturnValue = _cacheManager.Get(key);
                return;
            }

            invocation.Proceed();
            _cacheManager.Add(key, invocation.ReturnValue, _duration);
        }
    }
}
