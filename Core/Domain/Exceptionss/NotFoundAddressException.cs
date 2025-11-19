using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptionss
{
    public sealed class NotFoundAddressException(string user):NotFoundException($"Not Found The User {user} Address")
    {
    }
}
