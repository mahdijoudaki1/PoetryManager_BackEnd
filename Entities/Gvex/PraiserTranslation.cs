using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Entities
{
    public class PraiserTranslation : BaseEntity
    {
        public string FullName { get; set; }
        public string Biography { get; set; }
        public Praiser Praiser { get; set; }
        public int PraiserId { get; set; }
        public Language Language { get; set; }
        public int LanguageId { get; set; }

        public class PraiserTranslationConfiguration : IEntityTypeConfiguration<PraiserTranslation>
        {
            public void Configure(EntityTypeBuilder<PraiserTranslation> builder)
            {

                builder.HasOne(p => p.Praiser).WithMany(c => c.PraiserTranslations).HasForeignKey(p => p.PraiserId);
                builder.HasOne(p => p.Language).WithMany(c => c.PraiserTranslations).HasForeignKey(p => p.LanguageId);
            }
        }
    }
}
