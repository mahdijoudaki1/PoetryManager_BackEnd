using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Entities
{
    public class CategoryTitle : BaseEntity
    {
        public string Symbol { get; set; }
        public string Title { get; set; }

        public ICollection<CategoryTranslation> CategoryTranslations { get; set; }
        public ICollection<CategoryTree> CategoryTrees { get; set; }

    }
}
