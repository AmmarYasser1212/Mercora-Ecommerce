using Mercora.Infrastructure.Data;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mercora.Infrastructure.Interfaces
{
    public interface ITokenService
    {
        Task<SecurityToken> GenerateJwtAsync(AppUser user);
        void RevokeAllAsync(AppUser user);

    }
}
