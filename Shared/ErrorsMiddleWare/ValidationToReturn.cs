using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Shared.ErrorsMiddleWare
{
    public class ValidationToReturn
    {
        public int StatusCode { get; set; }=HttpStatusCode.BadRequest.GetHashCode();
        public string Message { get; set; }= "Validation Error";
        public IEnumerable<ValidationErrorsToReturn> Errors { get; set; } = [];
    }
}
