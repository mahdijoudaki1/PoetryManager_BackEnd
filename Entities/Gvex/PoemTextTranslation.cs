using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Entities
{
    public class PoemTextTranslation : BaseEntity
    {
        public PoemText PoemText { get; set; }
        public int PoemTextId { get; set; }
        public Language Language { get; set; }
        public int LanguageId { get; set; }

        public string PoemLines { get; set; }

        public class PoemTextTranslationConfiguration : IEntityTypeConfiguration<PoemTextTranslation>
        {
            public void Configure(EntityTypeBuilder<PoemTextTranslation> builder)
            {

                builder.HasOne(p => p.PoemText).WithMany(c => c.PoemTextTranslations).HasForeignKey(p => p.PoemTextId);
                builder.HasOne(p => p.Language).WithMany(c => c.PoemTextTranslations).HasForeignKey(p => p.LanguageId);
            }
        }
    }
}
