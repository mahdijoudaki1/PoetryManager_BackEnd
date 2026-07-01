using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Entities
{
    public class CategoryTranslation : BaseEntity
    {
        public string Symbol { get; set; }
        public string Title { get; set; }
        public CategoryTitle CategoryTitle { get; set; }
        public int CategoryTitleId { get; set; }
        public Language Language { get; set; }
        public int LanguageId { get; set; }

        public class CategoryTranslationConfiguration : IEntityTypeConfiguration<CategoryTranslation>
        {
            public void Configure(EntityTypeBuilder<CategoryTranslation> builder)
            {

                builder.HasOne(p => p.CategoryTitle).WithMany(c => c.CategoryTranslations).HasForeignKey(p => p.CategoryTitleId);
                builder.HasOne(p => p.Language).WithMany(c => c.CategoryTranslations).HasForeignKey(p => p.LanguageId);
            }
        }
    }
}
