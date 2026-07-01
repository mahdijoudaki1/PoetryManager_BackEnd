using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Entities
{
    public class Panel : BaseEntity
    {
        public Panel()
        {
            IsActive = true;
        }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public bool IsActive { get; set; }
        public string LinkImg { get; set; }
    }
}
