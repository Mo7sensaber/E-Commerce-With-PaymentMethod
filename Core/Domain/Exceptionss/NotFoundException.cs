using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptionss
{
    public abstract class NotFoundException(string Massege):Exception(Massege)
    {
    }
}
