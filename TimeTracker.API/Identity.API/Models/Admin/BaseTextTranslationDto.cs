using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class BaseTextTranslationDto : BaseDto<BaseTextTranslationDto, BaseTextTranslation>
    {
        public string Text { get; set; }
        public int BaseTextId { get; set; }
        public int LanguageId { get; set; }
    }  
    public class BaseTextTranslationSearchDto : BaseDto<BaseTextTranslationSearchDto, BaseTextTranslation>
    {
        public string Text { get; set; }
        public int BaseTextId { get; set; }
        public int LanguageId { get; set; }
        public string LanguageTitle { get; set; }

    }
}
