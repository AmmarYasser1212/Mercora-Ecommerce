using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mercora.Domain.Exceptions
{
    public class ValidationException : AppException
    {
        public override int StatusCode => 400;
        public ValidationException(string message) : base(message) { }
    }
}
