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
    internal class EmployeesConfigurations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(E => E.Id);
            builder.Property(E => E.Name).IsRequired().HasColumnType("nvarchar").HasMaxLength(256);
            builder.Property(E => E.Position).IsRequired(false).HasDefaultValue("Junior");
            builder.Property(E => E.Address).IsRequired(false);
            builder.Property(E => E.Gender).HasColumnType("char(1)");
        }
    }
}
