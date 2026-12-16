using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Security.Encryption
{
    public class SecurityKeyHelper
    {
        // This method creates a symmetric security key from the provided string key. (Bu yöntem, sağlanan dize anahtarından simetrik bir güvenlik anahtarı oluşturur.)
        // It converts the string key to a byte array using UTF8 encoding and then creates a SymmetricSecurityKey object.( Dize anahtarını UTF8 kodlaması kullanarak bir bayt dizisine dönüştürür ve ardından bir SymmetricSecurityKey nesnesi oluşturur.)
        public static SecurityKey CreateSecurityKey(string securityKey)
        {
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey));
        }
    }
}
