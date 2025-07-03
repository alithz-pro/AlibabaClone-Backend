using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlibabaClone.Domain.Aggregates.TransactionAggregates;

namespace AlibabaClone.Infrastructure.Configurations.TransactionConfigurations
{
    public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
    {
        public void Configure(EntityTypeBuilder<Coupon> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Code)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.HasIndex(c => c.Code)
                   .IsUnique(true);

            builder.Property(c => c.MaxDiscountAmount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(c => c.DiscountPercentage)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired(false);

            builder.Property(c => c.MinBaseAmount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(c => c.ExpiryDate)
                   .IsRequired();

            builder.Property(c => c.MaxUsages)
                   .IsRequired();

            builder.Property(c => c.MaxUsagesPerAccount)
                   .IsRequired();

            builder.Property(c => c.IsActive)
                   .IsRequired();

            builder.Property(c => c.Description)
                .IsRequired()
                .HasMaxLength(512)
                .IsUnicode(false);


            builder.HasOne(c => c.Account)
                   .WithMany(a => a.Coupons)
                   .HasForeignKey(c => c.AccountId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
