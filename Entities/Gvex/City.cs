using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace Entities
{
    public class City : BaseEntity
    {
        public string Symbol { get; set; }
        public string Title { get; set; }
        public int CountryId { get; set; }
        public Country Country { get; set; }

        public ICollection<Author> Authors { get; set; }
        public ICollection<Praiser> Praisers { get; set; }

        public class CityConfiguration : IEntityTypeConfiguration<City>
        {
            public void Configure(EntityTypeBuilder<City> builder)
            {

                builder.HasOne(p => p.Country).WithMany(c => c.Citys).HasForeignKey(p => p.CountryId);
            }
        }
    }
}
