using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class LinksDto : BaseDto<LinksDto, Links>
    {
        public string Site { get; set; }
        public string LinkPage { get; set; }
        public string LinkEmbed { get; set; }
        public string Format { get; set; }
        public string Description { get; set; }
        public int LanguageId { get; set; }
        public int PoemId { get; set; }
    }
    public class LinksResFilterDto : BaseDto<LinksResFilterDto, Links>
    {
        public string Site { get; set; }
        public string LinkPage { get; set; }
        public string LinkEmbed { get; set; }
        public string Format { get; set; }
        public string Description { get; set; }
        public int LanguageId { get; set; }
        public string LanguageSymbol { get; set; }
        public string LanguageFormat { get; set; }
        public string LanguageTitle { get; set; }
        public string PoemSubject { get; set; }
        public string PoemDescription { get; set; }
        public int PoemId { get; set; }
    }
    public class LinksSearchDto
    {
        public int? Id { get; set; }
        public int? LanguageId { get; set; }
        public int PoemId { get; set; }
    }
}
