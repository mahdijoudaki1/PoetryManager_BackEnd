using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Admin
{
    public class BaseTextCrDto : BaseDto<BaseTextCrDto, BaseText>
    {
        public string Text { get; set; }
    }
}
