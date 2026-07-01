using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class SocialNetworkCrDto
    {
        public int? Id { get; set; }
        public IFormFile LinkImage { get; set; }
        public string Title { get; set; }
        public string Link { get; set; }

    }  
    public class SocialNetworkDto : BaseDto<SocialNetworkDto, SocialNetwork>
    {
        public string Link { get; set; }
        public string LinkImage { get; set; }
        public string Title { get; set; }

    }
}
