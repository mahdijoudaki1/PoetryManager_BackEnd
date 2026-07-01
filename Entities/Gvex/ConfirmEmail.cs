using DNTPersianUtils.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Entities
{
    public class ConfirmEmail : BaseEntity
    {
        public ConfirmEmail()
        {
            Date = DateTime.UtcNow;
        }
        public DateTime Date { get; set; }
        public int Code { get; set; }
        public string TypeConfirm { get; set; }
        public int UserId { get; set; }
        public User Users { get; set; }
    }

    public class ConfirmEmailConfiguration : IEntityTypeConfiguration<ConfirmEmail>
    {
        public void Configure(EntityTypeBuilder<ConfirmEmail> builder)
        {

            builder.HasOne(p => p.Users).WithMany(c => c.ConfirmEmails).HasForeignKey(p => p.UserId);
        }
    }
}
