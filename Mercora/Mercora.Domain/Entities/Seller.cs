using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mercora.Domain.Entities
{
   public class Seller
    {
        public Guid UserId { get; set; }

        public bool IsApproved { get; set; }

        public User User { get; set; } = null!;

    }
}
