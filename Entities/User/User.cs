using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Entities
{
    public class User : IdentityUser<int>, IEntity<int>
    {
        public User()
        {
            IsActive = true;
            IsDeleted = false;
            IsConfirmed = false;
        }

        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public DateTime DateResetPass { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsConfirmed { get; set; }
        public DateTime ExpToken { get; set; }
        public string TokenForgetPass { get; set; }
        public string OTPForgetPass { get; set; }
        public DateTime LastLoginDate { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public Country? Country { get; set; }
        public int? CountryId { get; set; }
        public Language Language { get; set; }
        public int? LanguageId { get; set; }

        public ICollection<ConfirmEmail> ConfirmEmails { get; set; }
        public class UserConfiguration : IEntityTypeConfiguration<User>
        {
            public void Configure(EntityTypeBuilder<User> builder)
            {

                builder.HasOne(p => p.Country).WithMany(c => c.Users).HasForeignKey(p => p.CountryId);
                builder.HasOne(p => p.Language).WithMany(c => c.Users).HasForeignKey(p => p.LanguageId);
            }
        }

    }
}
