using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class PoemTextsTranslationDeleteDto 
    {
        public int LanguageId { get; set; }
        public int PoemId { get; set; }

    } 
    public class PoemTextsTranslationDto 
    {
        public int LanguageId { get; set; }
        public int PoemId { get; set; }
        public List<PoemTextTranslationDto> PoemLines { get; set; }

    }
    public class PoemTextTranslationDto
    {
        public int PoemTextId { get; set; }
        public string PoemLines { get; set; }

    }
    public class PoemTextTranslationFilterDto : BaseDto<PoemTextTranslationFilterDto, PoemTextTranslation>
    {
        public int PoemTextPoemId { get; set; }
        public int PoemTextId { get; set; }

        public int LanguageId { get; set; }

        public string PoemLines { get; set; }
    } 
    public class PoemTextGetLanguageFilterDto : BaseDto<PoemTextGetLanguageFilterDto, PoemTextTranslation>
    {
        public int PoemTextId { get; set; }
        public int LanguageId { get; set; }
        public string LanguageSymbol { get; set; }
        public string LanguageFormat { get; set; }
        public string LanguageTitle { get; set; }

    }
    public class PoemTextTranslationSearchModel
    {
        public Pagination? Pagination { get; set; }
        public int PoemId { get; set; }
        public int LanguageId { get; set; }

    } 
}
