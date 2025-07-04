using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Configurations.AccountConfigurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.PhoneNumber)
                   .IsRequired()
                   .IsUnicode()
                   .HasMaxLength(20);

            builder.Property(a => a.Password)
                   .IsRequired()
                   .IsUnicode(false)
                   .IsFixedLength(true)
                   .HasMaxLength(255);


            builder.Property(a => a.Email)
                   .IsUnicode(false)
                   .HasMaxLength(255);

            builder.Property(a => a.CurrentBalance)
                   .HasColumnType("decimal(18,2)");


            builder.HasOne(a => a.Person)
                   .WithOne()
                   .HasForeignKey<Account>(a => a.PersonId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
