using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class InfoDto : BaseDto<InfoDto, Info>
    {
        public string InfoText { get; set; }
        public string HelpText { get; set; }
        public string ConnectText { get; set; }
        public string RequestText { get; set; }
        public string CollaborationRequestText { get; set; }
        public ICollection<InfoTranslation> InfoTranslation { get; set; }

    }
    public class InfoTranslationDto : BaseDto<InfoTranslationDto, InfoTranslation>
    {
        public string InfoText { get; set; }
        public string HelpText { get; set; }
        public string ConnectText { get; set; }
        public int LanguageId { get; set; }
        public string LanguageTitle { get; set; }
        public string RequestText { get; set; }
        public string CollaborationRequestText { get; set; }
    }
}
