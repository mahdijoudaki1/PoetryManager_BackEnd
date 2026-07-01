using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace Entities
{
    public class Poem : BaseEntity
    {
        public Poem()
        {
            IsOffer = false;
        }
        public DateTime? CreatedAt { get; set; }
        public int Show { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public bool IsOffer { get; set; }
        public Author Author { get; set; }
        public int AuthorId { get; set; }
        public Language BaseLanguage { get; set; }
        public int BaseLanguageId { get; set; }
        public int CategoryTreeId { get; set; }
        public CategoryTree CategoryTree { get; set; }
        public ICollection<Links> Linkss { get; set; }
        public ICollection<PoemTranslation> PoemTranslations { get; set; }
        public ICollection<PoemText> PoemTexts { get; set; }
        public ICollection<PoemPraiser> PoemPraisers { get; set; }

        public class PoemConfiguration : IEntityTypeConfiguration<Poem>
        {
            public void Configure(EntityTypeBuilder<Poem> builder)
            {

                builder.HasOne(p => p.Author).WithMany(c => c.Poems).HasForeignKey(p => p.AuthorId);
                builder.HasOne(p => p.BaseLanguage).WithMany(c => c.Poems).HasForeignKey(p => p.BaseLanguageId);
                builder.HasOne(p => p.CategoryTree).WithMany(c => c.Poems).HasForeignKey(p => p.CategoryTreeId);
            }
        }
    }
}
