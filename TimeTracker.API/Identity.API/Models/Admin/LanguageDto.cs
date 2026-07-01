using Entities;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class LanguageDto : BaseDto<LanguageDto, Language>
    {
        public string Symbol { get; set; }
        public string Title { get; set; }
        public string Format { get; set; }
        public bool IsInterface { get; set; }
    }

    public class LanguageSearchModel
    {
        public bool IsInterface { get; set; }
        public Pagination? Pagination { get; set; }
        public string Symbol { get; set; }
        public string Title { get; set; }
        public string Format { get; set; }
        public int? Id { get; set; }
    }
}
