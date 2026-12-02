using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mercora.Domain.Exceptions
{
    public class NotFoundException : AppException
    {
        public override int StatusCode => 404;
        public NotFoundException(string entity, object key)
            : base($"{entity} with id '{key}' was not found.") { }
    }
}
