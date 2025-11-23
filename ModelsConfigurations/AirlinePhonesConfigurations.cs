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
    internal class AirlinePhonesConfigurations : IEntityTypeConfiguration<Airline_Phones>
    {
        public void Configure(EntityTypeBuilder<Airline_Phones> builder)
        {
            builder.HasKey(A => new { A.Airline_Id, A.Phones });
            builder.HasOne(A =>A.Airline).WithMany(I=>I.Phones).HasForeignKey(A=>A.Airline_Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
