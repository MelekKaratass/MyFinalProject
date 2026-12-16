using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.IoC
{
    public static class ServiceTool
    {
        // This class provides a tool for managing service dependencies in an application. It allows for the creation of a service provider and provides access to the service provider instance. (Bu sınıf, bir uygulamadaki hizmet bağımlılıklarını yönetmek için bir araç sağlar. Bir hizmet sağlayıcı oluşturulmasına ve hizmet sağlayıcı örneğine erişim sağlar.)
        public static IServiceProvider ServiceProvider { get; private set; }

        public static IServiceCollection Create(IServiceCollection services)
        {
            ServiceProvider = services.BuildServiceProvider();
            return services;
        }
    }
    }
