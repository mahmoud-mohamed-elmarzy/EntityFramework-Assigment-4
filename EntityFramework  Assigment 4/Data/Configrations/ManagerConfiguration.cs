using EntityFramework__Assigment_4.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFramework__Assigment_4.Data.Configrations
{
    public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.FullName)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(m => m.Email)
                .HasMaxLength(200)
                .IsRequired();

            builder.HasIndex(m => m.Email)
                .IsUnique();

            builder.Property(m => m.PhoneNumber)
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(m => m.HireDate)
                .IsRequired();

            builder.HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Tarek Hassan",
                    Email = "tarek.hassan@nationalbank.eg",
                    PhoneNumber = "01001112233",
                    HireDate = new DateTime(2020, 3, 1)
                },
                new Manager
                {
                    Id = 2,
                    FullName = "Hala Samir",
                    Email = "hala.samir@nationalbank.eg",
                    PhoneNumber = "01004445566",
                    HireDate = new DateTime(2021, 7, 15)
                }
            );
        }
    }
}
