using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Entities;

namespace Data.Repositories
{
    public interface IUserClaimRepository : IRepository<UserClaim>
    {
        Task<List<UserClaim>> GetClaimsByUser(string userId, CancellationToken cancellationToken);
        Task<List<string>> GetClaimValuesByUser(string userId,  CancellationToken cancellationToken);
        Task<List<UserClaim>> GetClaimByUser(string userId,  CancellationToken cancellationToken);
    }
}