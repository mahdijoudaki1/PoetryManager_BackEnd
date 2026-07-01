using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace Entities
{
    public class InfoTranslation : BaseEntity
    {
        public string InfoText { get; set; }
        public string HelpText { get; set; }
        public string ConnectText { get; set; }
        public Language Language { get; set; }
        public int LanguageId { get; set; }
        public Info Info { get; set; }
        public int InfoId { get; set; }
        public string RequestText { get; set; }
        public string CollaborationRequestText { get; set; }

        public class InfoTranslationConfiguration : IEntityTypeConfiguration<InfoTranslation>
        {
            public void Configure(EntityTypeBuilder<InfoTranslation> builder)
            {

                builder.HasOne(p => p.Info).WithMany(c => c.InfoTranslations).HasForeignKey(p => p.InfoId);
                builder.HasOne(p => p.Language).WithMany(c => c.InfoTranslations).HasForeignKey(p => p.LanguageId);
            }
        }
    }
}
