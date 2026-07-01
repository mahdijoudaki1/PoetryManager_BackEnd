using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Entities
{
    public class PoemTranslation : BaseEntity
    {
        public string Subject { get; set; }
        public string Description { get; set; }

        public Poem Poem { get; set; }
        public int PoemId { get; set; }
        public Language Language { get; set; }
        public int LanguageId { get; set; }


        public class PoemTranslationConfiguration : IEntityTypeConfiguration<PoemTranslation>
        {
            public void Configure(EntityTypeBuilder<PoemTranslation> builder)
            {

                builder.HasOne(p => p.Poem).WithMany(c => c.PoemTranslations).HasForeignKey(p => p.PoemId);
                builder.HasOne(p => p.Language).WithMany(c => c.PoemTranslations).HasForeignKey(p => p.LanguageId);
            }
        }
    }
}
