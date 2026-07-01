using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Common.Utilities;
using Entities;

namespace Data.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByUserAndPass(string username, string password, CancellationToken cancellationToken);
        Task<User> GetByUserName(string username, CancellationToken cancellationToken);
        Task<User> GetByUserId(int id, CancellationToken cancellationToken);        
        Task AddAsync(User user, string password, CancellationToken cancellationToken);
        Task UpdateSecurityStampAsync(User user, CancellationToken cancellationToken);
        Task UpdateLastLoginDateAsync(User user, CancellationToken cancellationToken);

    }
}