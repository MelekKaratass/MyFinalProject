using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Security.JWT
{

  
    public class TokenOptions
    {
        public string Audience { get; set; }
        public string Issuer { get; set; }
        public int AccessTokenExpiration { get; set; }
        public string SecurityKey { get; set; }
    }
}
//TokenOptions: TokenOptions, bir uygulamanın güvenlik belirteci (token) oluşturma ve doğrulama işlemleri için kullanılan yapılandırma seçeneklerini temsil eden bir sınıftır. Bu sınıf, token'ın hangi kullanıcılar veya istemciler tarafından kullanılabileceğini, hangi kaynaklara erişim izni vereceğini ve token'ın geçerlilik süresini belirlemek için kullanılır.
//TokenOptions sınıfı, genellikle bir uygulamanın güvenlik yapılandırmasını merkezi bir şekilde yönetmek ve token tabanlı kimlik doğrulama ve yetkilendirme işlemlerini kolaylaştırmak için kullanılır. Bu sınıf, uygulamanın güvenlik politikalarını ve token kullanımını kontrol etmek için önemli bir rol oynar.
//Configuration dosyasında (örneğin appsettings.json) TokenOptions ile ilgili ayarlar bulunabilir ve bu ayarlar uygulama başlatıldığında okunarak TokenOptions sınıfına atanabilir. Bu sayede uygulama, güvenlik belirteci oluşturma ve doğrulama işlemlerini yapılandırılmış seçeneklere göre gerçekleştirebilir.