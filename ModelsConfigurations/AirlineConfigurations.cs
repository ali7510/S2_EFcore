using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2_EFcore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S2_EFcore.ModelsConfigurations
{
    internal class AirlineConfigurations : IEntityTypeConfiguration<Airline>
    {
        public void Configure(EntityTypeBuilder<Airline> builder)
        {
            builder.HasKey(A=>A.Id);
            builder.Property(A => A.Name).HasColumnName("Airline_Name").HasColumnType("varchar").HasMaxLength(100).IsRequired();
            builder.Property(A => A.Contact_Person).IsRequired(false).HasDefaultValue("Ali");
            builder.Property(A => A.Address).HasMaxLength(100).IsRequired(false).HasDefaultValue("Street");

        }
    }
}
