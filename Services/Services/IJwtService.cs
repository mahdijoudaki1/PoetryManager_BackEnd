using Entities;
using System.Threading.Tasks;

namespace Services
{
    public interface IUserService
    {
        Task<AccessToken> GenerateAsync(User user, string? refreshToken);
    }
}