using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptionss
{
    public sealed class ProductNotFound(int id):NotFoundException($"Product {id} Not Found")
    {
    }
}
