using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace Entities
{
    public class PoemText : BaseEntity
    {
        public Poem Poem { get; set; }
        public int PoemId { get; set; }
        public string PoemLines { get; set; }
        public int Order { get; set; }
        public ICollection<PoemTextTranslation> PoemTextTranslations { get; set; }


        public class PoemTextConfiguration : IEntityTypeConfiguration<PoemText>
        {
            public void Configure(EntityTypeBuilder<PoemText> builder)
            {

                builder.HasOne(p => p.Poem).WithMany(c => c.PoemTexts).HasForeignKey(p => p.PoemId);
            }
        }
    }
}
