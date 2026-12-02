using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mercora.Domain.Entities
{
    public class User
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Email { get; set; } = null!;

        public string IdentityUserId { get; set; } = null!;

        [Required]
        [MinLength(3), MaxLength(50)]
        public string Name { get; set; } = null!;
        public string? Avatar { get; set; }

        public DateTime CreatedAt { get; set; }

        public Customer? Customer { get; set; }

        public Seller? Seller { get; set; }
    }
}
