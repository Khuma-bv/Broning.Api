using Broning.Models.Domain;
using Microsoft.AspNetCore.Identity;

namespace Broning.Repositories
{
    public interface ITokenRepository
    {
        string CreateJWTToken(ApplicationUser user, List<string> roles);
    }
}
