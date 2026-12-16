using Core.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Utilities.Security.JWT
{
    public interface ITokenHelper
    {
        // This method creates an access token for the specified user and their associated operation claims. (Bu yöntem, belirtilen kullanıcı ve ilişkili işlem hakları için bir erişim belirteci oluşturur.)
        AccessToken CreateToken(User user, List<OperationClaim> operationClaims);


    }
}
