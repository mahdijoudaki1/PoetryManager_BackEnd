using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;

namespace Entities
{
    public class PoemPraiser : BaseEntity
    {

        public Poem Poem { get; set; }
        public int PoemId { get; set; }
        public Praiser Praiser { get; set; }
        public int PraiserId { get; set; }
        public class PoemPraiserConfiguration : IEntityTypeConfiguration<PoemPraiser>
        {
            public void Configure(EntityTypeBuilder<PoemPraiser> builder)
            {

                builder.HasOne(p => p.Poem).WithMany(c => c.PoemPraisers).HasForeignKey(p => p.PoemId);
                builder.HasOne(p => p.Praiser).WithMany(c => c.PoemPraisers).HasForeignKey(p => p.PraiserId);
            }
        }
    }
}
