using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptionss
{
    public sealed class DelevaryMethodNotFound(int Id):NotFoundException($"This Mithod {Id} Not found")
    {
    }
}
