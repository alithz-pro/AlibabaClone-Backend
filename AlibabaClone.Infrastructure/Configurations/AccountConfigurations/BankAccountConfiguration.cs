using AlibabaClone.Domain.Aggregates.AccountAggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Configurations.AccountConfigurations
{
    public class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
    {
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.HasKey(ba => ba.Id);

            builder.Property(ba => ba.BankName)
                   .IsRequired(false)
                   .IsUnicode(false)
                   .HasMaxLength(64);

            builder.Property(ba => ba.CardNumber)
                   .IsRequired(false)
                   .IsUnicode (false)
                   .HasMaxLength (16);

            builder.Property(ba => ba.IBAN)
                   .IsRequired(false)
                   .IsUnicode(false)
                   .HasMaxLength(32);

            builder.Property(ba => ba.Number)
                   .IsRequired(false)
                   .IsUnicode(false)
                   .HasMaxLength(64);

            builder.HasIndex(ba => ba.Id).IsUnique();


            builder.HasOne(ba => ba.Account)
                   .WithOne(a => a.BankAccount)
                   .HasForeignKey<BankAccount>(ba => ba.AccountId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
