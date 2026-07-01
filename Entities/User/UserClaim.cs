using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    
    public class UserClaim : IdentityUserClaim<int>, IEntity<int>
    {
        public UserClaim()
        {
            IsActive = true;
        }

        public bool IsActive { get; set; }
        /******/
        //public int ProjectId { get; set; }
        

    }

    public class UserClaimConfiguration : IEntityTypeConfiguration<UserClaim>
    {
        public void Configure(EntityTypeBuilder<UserClaim> builder)
        {
            //builder.Property(p => p.UserName).IsRequired().HasMaxLength(100);
            //builder.HasOne(p => p.Project).WithMany(c => c.UserClaims).HasForeignKey(p => p.ProjectId);
        }
    }

    
}


