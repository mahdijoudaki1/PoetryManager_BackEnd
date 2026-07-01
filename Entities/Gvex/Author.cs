using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace Entities
{
    public class Author : BaseEntity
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

        public ICollection<AuthorTranslation> AuthorTranslations { get; set; }
        public ICollection<Poem> Poems { get; set; }

        public class AuthorConfiguration : IEntityTypeConfiguration<Author>
        {
            public void Configure(EntityTypeBuilder<Author> builder)
            {

                builder.HasOne(p => p.Country).WithMany(c => c.Authors).HasForeignKey(p => p.CountryId);
                builder.HasOne(p => p.City).WithMany(c => c.Authors).HasForeignKey(p => p.CityId);
            }
        }
    }
}
