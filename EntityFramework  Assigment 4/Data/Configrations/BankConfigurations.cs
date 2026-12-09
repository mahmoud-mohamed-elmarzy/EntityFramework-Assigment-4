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
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(b => b.Code);

            builder.Property(b => b.Code)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(b => b.Name)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(b => b.Address)
                .HasMaxLength(250)
                .IsRequired();

            builder.Property(b => b.PhoneNumber)
                .HasMaxLength(30)
                .IsRequired();

            builder.HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Branch>(b => b.ManagerId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasData(
                new Branch
                {
                    Code = "CAI-01",
                    Name = "Cairo Main Branch",
                    Address = "10 Tahrir Square, Cairo, Egypt",
                    PhoneNumber = "0227940001",
                    ManagerId = 1
                },
                new Branch
                {
                    Code = "ALX-01",
                    Name = "Alexandria Branch",
                    Address = "25 Saad Zaghloul St, Alexandria, Egypt",
                    PhoneNumber = "034860002",
                    ManagerId = 2
                }
            );
        }
    }
    }
