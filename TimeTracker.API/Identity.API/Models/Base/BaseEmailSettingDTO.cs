using Entities;
using Entities.Gvex;
using System;
using System.Collections.Generic;
using WebFramework.Api;

namespace GVEX.API.Models.Base
{
    public class EmailSettingDTO : BaseDto<EmailSettingDTO, EmailSetting, int>
    {

        public string Mail { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
    }

}
