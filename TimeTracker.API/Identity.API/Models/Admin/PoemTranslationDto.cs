using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class PoemTranslationDto : BaseDto<PoemTranslationDto, PoemTranslation>
    {
        public string Subject { get; set; }
        public string Description { get; set; }
        public int PoemId { get; set; }
        public int LanguageId { get; set; }

    }
    public class PoemTranslationFilterDto : BaseDto<PoemTranslationFilterDto, PoemTranslation>
    {
        public string Subject { get; set; }
        public string Description { get; set; }

        public DateTime? PoemCreatedAt { get; set; }
        public string PoemSubject { get; set; }
        public string PoemDescription { get; set; }
        public int PoemAuthorId { get; set; }
        public int PoemBaseLanguageId { get; set; }
        public int PoemId { get; set; }
        public string LanguageSymbol { get; set; }
        public string LanguageFormat { get; set; }
        public string LanguageTitle { get; set; }
        public int LanguageId { get; set; }
    }
    public class PoemTranslationSearchModel
    {
        public Pagination? Pagination { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public int? PoemId { get; set; }
        public int? LanguageId { get; set; }
        public int? Id { get; set; }
    }
}
