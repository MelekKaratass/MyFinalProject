using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Security.Encryption
{
    // This class provides helper methods for creating signing credentials used in token generation.(Bu sınıf, token oluşturma sırasında kullanılan imzalama kimlik bilgilerini oluşturmak için yardımcı yöntemler sağlar.)
    public class SigningCredentialsHelper
    {
        public static SigningCredentials CreateSigningCredentials(SecurityKey securityKey)
        {
            return new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512Signature);
        }
    }
}
