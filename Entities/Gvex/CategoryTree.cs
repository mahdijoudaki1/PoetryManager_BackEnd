using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;
using System.Drawing;

namespace Entities
{
    public class CategoryTree : BaseEntity
    {
        public int? CategoryTreeSId { get; set; }
        public CategoryTree CategoryTreeS { get; set; }

        public int CategoryTitleId { get; set; }
        public CategoryTitle CategoryTitle { get; set; }

        public ICollection<CategoryTree> CategoryTrees { get; set; }
        public ICollection<Poem> Poems { get; set; }


        public class CategoryTreeConfiguration : IEntityTypeConfiguration<CategoryTree>
        {
            public void Configure(EntityTypeBuilder<CategoryTree> builder)
            {

                builder.HasOne(p => p.CategoryTreeS).WithMany(c => c.CategoryTrees).HasForeignKey(p => p.CategoryTreeSId);
                builder.HasOne(p => p.CategoryTitle).WithMany(c => c.CategoryTrees).HasForeignKey(p => p.CategoryTitleId);
            }
        }
    }
}
