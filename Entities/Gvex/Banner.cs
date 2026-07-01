using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace Entities
{
    public class Banner : BaseEntity
    {
        public string LinkImage { get; set; }
        public string Url { get; set; }
        public string Title { get; set; }
    }
}
