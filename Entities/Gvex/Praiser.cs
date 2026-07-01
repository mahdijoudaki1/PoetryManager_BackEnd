using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace Entities
{
    public class Praiser : BaseEntity
    {
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        public string LinkImage { get; set; }
        public string FullName { get; set; }
        public string Biography { get; set; }
        public Country Country { get; set; }
        public int? CountryId { get; set; }
        public City City { get; set; }
        public int? CityId { get; set; }

        public ICollection<PraiserTranslation> PraiserTranslations { get; set; }
        public ICollection<PoemPraiser> PoemPraisers { get; set; }


        public class PraiserConfiguration : IEntityTypeConfiguration<Praiser>
        {
            public void Configure(EntityTypeBuilder<Praiser> builder)
            {

                builder.HasOne(p => p.Country).WithMany(c => c.Praisers).HasForeignKey(p => p.CountryId);
                builder.HasOne(p => p.City).WithMany(c => c.Praisers).HasForeignKey(p => p.CityId);
            }
        }
    }
}
