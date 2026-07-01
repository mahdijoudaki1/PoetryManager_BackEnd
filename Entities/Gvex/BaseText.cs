using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace Entities
{
    public class BaseText : BaseEntity
    {
        public string Text { get; set; }
        public ICollection<BaseTextTranslation> BaseTextTranslations { get; set; }

    }
}
