using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class PoemTextDto
    {
        public int PoemId { get; set; }
        public List<string> PoemLines { get; set; }
    }
    public class PoemTextEditesDto
    {
        public int PoemId { get; set; }
        public List<PoemTextEditeDto> PoemLines { get; set; }
    }
    public class PoemTextEditeDto
    {
        public int PoemLinesId { get; set; }
        public string PoemLines { get; set; }
    }
    public class PoemTextFilterDto : BaseDto<PoemTextFilterDto, PoemText>
    {
        public int PoemId { get; set; }
        public string PoemLines { get; set; }
        public int Order { get; set; }
    }
    public class PoemTextSearchModel
    {
        public bool? IsAllTrans { get; set; }
        public Pagination? Pagination { get; set; }
        public int PoemId { get; set; }
    }
}
