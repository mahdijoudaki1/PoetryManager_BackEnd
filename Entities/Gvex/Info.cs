using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace Entities
{
    public class Info : BaseEntity
    {
        public string InfoText { get; set; }
        public string HelpText { get; set; }
        public string ConnectText { get; set; }
        public string RequestText { get; set; }
        public string CollaborationRequestText { get; set; }
        public ICollection<InfoTranslation> InfoTranslations { get; set; }
    }
}
