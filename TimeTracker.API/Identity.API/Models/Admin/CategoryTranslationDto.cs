using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class CategoryTranslationDto : BaseDto<CategoryTranslationDto, CategoryTranslation>
    {
        public string Symbol { get; set; }
        public string Title { get; set; }
        public int CategoryTitleId { get; set; }
        public int LanguageId { get; set; }
    }
    public class CategoryTranslationFilterDto : BaseDto<CategoryTranslationFilterDto, CategoryTranslation>
    {
        public string Symbol { get; set; }
        public string Title { get; set; }
        public int CategoryTitleId { get; set; }
        public int LanguageId { get; set; }
        public string LanguageSymbol { get; set; }
        public string LanguageFormat { get; set; }
        public string LanguageTitle { get; set; }
    }
    public class CategoryTranslationSearchModel
    {
        public Pagination? Pagination { get; set; }
        public string Symbol { get; set; }
        public string Title { get; set; }
        public int? CategoryTitleId { get; set; }
        public int? LanguageId { get; set; }
        public int? Id { get; set; }
    }
}
