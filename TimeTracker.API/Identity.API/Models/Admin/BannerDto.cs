using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class BannerCrDto
    {
        public int? Id { get; set; }
        public IFormFile LinkImage { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }

    }  
    public class BannerDto : BaseDto<BannerDto, Banner>
    {
        public string LinkImage { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }

    }
}
