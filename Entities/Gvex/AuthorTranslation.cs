using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Entities
{
    public class AuthorTranslation : BaseEntity
    {
        public string FullName { get; set; }
        public string Biography { get; set; }
        public Author Author { get; set; }
        public int AuthorId { get; set; }
        public Language Language { get; set; }
        public int LanguageId { get; set; }

        public class AuthorTranslationConfiguration : IEntityTypeConfiguration<AuthorTranslation>
        {
            public void Configure(EntityTypeBuilder<AuthorTranslation> builder)
            {

                builder.HasOne(p => p.Author).WithMany(c => c.AuthorTranslations).HasForeignKey(p => p.AuthorId);
                builder.HasOne(p => p.Language).WithMany(c => c.AuthorTranslations).HasForeignKey(p => p.LanguageId);
            }
        }
    }
}
