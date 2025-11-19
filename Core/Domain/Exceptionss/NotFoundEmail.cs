using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptionss
{
    public sealed class NotFoundEmail(string Email):NotFoundException($"This Email {Email} NotFound")
    {
    }
}
