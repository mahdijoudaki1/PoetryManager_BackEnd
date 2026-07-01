
using System.Collections.Generic;
using System;
using Entities;
using WebFramework.Api;
using Microsoft.AspNetCore.Http;

namespace GVEX.API.Models.Panel
{
    public class BanerCreateDto : BaseDto<BanerCreateDto, Entities.Panel, int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Key { get; set; }
        public string LinkImg { get; set; }
    }

    public class BanerCreateNewDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Key { get; set; }
        public IFormFile Img { get; set; }
    }

    public class BanerFilterResultDto
    {
        public List<BanerCreateDto> DataList { get; set; }
        public long? ResultCount { get; set; }
    }
}
