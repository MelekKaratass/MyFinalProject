using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Security.JWT
{
    //Access token :Erişim belirteci, bir kullanıcının kimliğini doğrulamak ve belirli kaynaklara erişim izni vermek için kullanılan bir güvenlik belirtecidir. Genellikle bir kullanıcı oturum açtığında veya kimlik doğrulama işlemi tamamlandığında oluşturulur ve kullanıcının yetkilendirilmiş olduğu kaynaklara erişim sağlamak için kullanılır.
    public class AccessToken
    {
        public string Token { get; set; }//Token: Erişim belirtecinin kendisini temsil eder. Bu, genellikle bir dize (string) olarak ifade edilen ve kullanıcıya ait kimlik doğrulama bilgilerini içeren bir değerdir. Bu belirteç, kullanıcının yetkilendirilmiş olduğu kaynaklara erişim sağlamak için kullanılır.Jwt (JSON Web Token) formatında olabilir ve belirli bir süre boyunca geçerli olabilir.
        public DateTime Expiration { get; set; }//Expiration: Erişim belirtecinin geçerlilik süresini temsil eder. Bu tarih ve saat, belirtecin ne zaman sona ereceğini belirtir. Belirtilen tarihten sonra, belirteç geçersiz hale gelir ve kullanıcıya yeniden kimlik doğrulama yapması gerekebilir.
    }
}
