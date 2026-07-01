using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace Entities
{
    public class Links : BaseEntity
    {
        public string Site { get; set; }
        public string LinkPage { get; set; }
        public string LinkEmbed { get; set; }
        public string Format { get; set; }
        public string Description { get; set; }
        public Language Language { get; set; }
        public int LanguageId { get; set; }
        public Poem Poem { get; set; }
        public int PoemId { get; set; }


        public class LinksConfiguration : IEntityTypeConfiguration<Links>
        {
            public void Configure(EntityTypeBuilder<Links> builder)
            {

                builder.HasOne(p => p.Language).WithMany(c => c.Linkss).HasForeignKey(p => p.LanguageId);
                builder.HasOne(p => p.Poem).WithMany(c => c.Linkss).HasForeignKey(p => p.PoemId);
            }
        }
    }
}
