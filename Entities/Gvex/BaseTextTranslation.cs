using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Entities
{
    public class BaseTextTranslation : BaseEntity
    {
        public string Text { get; set; }
        public BaseText BaseText { get; set; }
        public int BaseTextId { get; set; }
        public Language Language { get; set; }
        public int LanguageId { get; set; }

        public class BaseTextTranslationConfiguration : IEntityTypeConfiguration<BaseTextTranslation>
        {
            public void Configure(EntityTypeBuilder<BaseTextTranslation> builder)
            {

                builder.HasOne(p => p.BaseText).WithMany(c => c.BaseTextTranslations).HasForeignKey(p => p.BaseTextId);
                builder.HasOne(p => p.Language).WithMany(c => c.BaseTextTranslations).HasForeignKey(p => p.LanguageId);
            }
        }
    }
}
