using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mercora.Domain.Exceptions
{
    public abstract class AppException : Exception
    {
        public abstract int StatusCode { get; }
        protected AppException(string Message) : base(Message) { }

    }

  
}
