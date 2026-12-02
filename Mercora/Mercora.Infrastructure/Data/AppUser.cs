using Mercora.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mercora.Infrastructure.Data
{
    public class AppUser : IdentityUser
    {
        public List<RefreshToken>? RefreshTokens { get; set; }
    }
}
