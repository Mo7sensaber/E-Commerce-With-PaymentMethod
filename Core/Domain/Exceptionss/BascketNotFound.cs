using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptionss
{
    public sealed class BascketNotFound(string id) : NotFoundException($"Bascket {id} Not Found")
    {
    }
}
