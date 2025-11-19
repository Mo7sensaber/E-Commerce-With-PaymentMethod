using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptionss
{
    public sealed class OrderNotFound(Guid id) : NotFoundException($"Order with Id {id} was not found.")
    {
    }
}
