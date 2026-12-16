using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Core.Extensions
{// This class provides extension methods for the ClaimsPrincipal class, allowing easy retrieval of claims and roles associated with a user. (Bu sınıf, ClaimsPrincipal sınıfı için genişletme yöntemleri sağlar ve bir kullanıcıyla ilişkili hakları ve rolleri kolayca almayı sağlar.)
    public static class ClaimsPrincipalExtensions
    {
        public static List<string> Claims(this ClaimsPrincipal claimsPrincipal, string claimType)
        {
            var result = claimsPrincipal?.FindAll(claimType)?.Select(x => x.Value).ToList();
            return result;
        }

        public static List<string> ClaimRoles(this ClaimsPrincipal claimsPrincipal)
        {
            return claimsPrincipal?.Claims(ClaimTypes.Role);
        }
    }
}
