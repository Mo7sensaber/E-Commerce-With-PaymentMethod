using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptionss
{
    public sealed class BadRequestException(List<string> Errors) : Exception("Validation Eror")
    {
        public List<string> Errors { get; } = Errors;
    }
}
