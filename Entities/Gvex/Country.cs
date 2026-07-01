using DNTPersianUtils.Core.IranCities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Entities
{
    public class Country : BaseEntity
    {
        public string Symbol { get; set; }
        public string Title { get; set; }

        public ICollection<Author> Authors { get; set; }
        public ICollection<City> Citys { get; set; }
        public ICollection<User> Users { get; set; }
        public ICollection<Praiser> Praisers { get; set; }
    }
}
