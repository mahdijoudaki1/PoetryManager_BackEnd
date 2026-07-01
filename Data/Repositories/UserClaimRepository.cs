using Common;
using Common.Exceptions;
using Common.IdentityHelper;
using Common.Utilities;
using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public class UserClaimRepository : Repository<UserClaim>, IUserClaimRepository, IScopedDependency
    {
        public UserClaimRepository(ApplicationDbContext dbContext)
            : base(dbContext)
        {
        }

        public Task<List<UserClaim>> GetClaimsByUser(string userId, CancellationToken cancellationToken)
        {
            return Table.Where(p => p.UserId == int.Parse(userId) ).ToListAsync<UserClaim>();
        }

        public Task<List<string>> GetClaimValuesByUser(string userId, CancellationToken cancellationToken)
        {
            return Table.Where(p => p.UserId == int.Parse(userId)).Select(c=>c.ClaimValue).ToListAsync<string>();
        }

        public Task<List<UserClaim>> GetClaimByUser(string userId, CancellationToken cancellationToken)
        {
            return Table.Where(p => p.UserId == int.Parse(userId)).ToListAsync<UserClaim>();
        }

    }
}
