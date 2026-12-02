using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mercora.Application.Exceptions
{
    public class NotFoundException(string entity,Guid id) : Exception($"the entity {entity} with id '{id}' not found!")
    {
    }
}
