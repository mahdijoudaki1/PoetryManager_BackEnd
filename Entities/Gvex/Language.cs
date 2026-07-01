using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Entities
{
    public class Language : BaseEntity
    {
        public string Symbol { get; set; }
        public string Title { get; set; }
        public string Format { get; set; }
        public bool IsInterface { get; set; }

        public ICollection<AuthorTranslation> AuthorTranslations { get; set; }
        public ICollection<PoemTranslation> PoemTranslations { get; set; }
        public ICollection<Poem> Poems { get; set; }
        public ICollection<PoemText> PoemTexts { get; set; }
        public ICollection<PoemTextTranslation> PoemTextTranslations { get; set; }
        public ICollection<User> Users { get; set; }
        public ICollection<Links> Linkss { get; set; }
        public ICollection<CategoryTranslation> CategoryTranslations { get; set; }
        public ICollection<PraiserTranslation> PraiserTranslations { get; set; }
        public ICollection<BaseTextTranslation> BaseTextTranslations { get; set; }
        public ICollection<InfoTranslation> InfoTranslations { get; set; }


    }
}
