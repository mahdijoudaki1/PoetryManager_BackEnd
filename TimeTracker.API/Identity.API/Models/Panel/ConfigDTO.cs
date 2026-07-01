
using System.Collections.Generic;
using System;
using Entities;
using WebFramework.Api;

namespace GVEX.API.Models.Panel
{
    public class ConfigCreateDto : BaseDto<ConfigCreateDto, Entities.ConfigDashboard, int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class ConfigFilterResultDto
    {
        public List<ConfigCreateDto> DataList { get; set; }
        public long? ResultCount { get; set; }
    }
}
