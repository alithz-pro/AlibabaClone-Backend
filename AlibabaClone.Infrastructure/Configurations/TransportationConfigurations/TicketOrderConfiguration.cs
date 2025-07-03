using AlibabaClone.Domain.Aggregates.TransportationAggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Configurations.TransportationConfigurations
{
    public class TicketOrderConfiguration : IEntityTypeConfiguration<TicketOrder>
    {
        public void Configure(EntityTypeBuilder<TicketOrder> builder)
        {
            builder.HasKey(to => to.Id);

            builder.Property(to => to.TransactionId)
                   .IsRequired();

            builder.Property(to => to.BuyerId)
                   .IsRequired();

            builder.Property(to => to.CreatedAt)
                   .IsRequired();

            builder.Property(to => to.SerialNumber)
                    .IsRequired()
                    .HasMaxLength(64)
                    .IsUnicode(false);
            builder.HasIndex(to => to.SerialNumber)
                   .IsUnique();

            builder.Property(to => to.Description)
                   .HasMaxLength(256)
                   .IsUnicode(false);


            builder.HasOne(to => to.Transportation)
                   .WithMany(t => t.TicketOrders)
                   .HasForeignKey(to => to.TransportationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(to => to.Buyer)
                   .WithMany(a => a.BoughtTicketOrders)
                   .HasForeignKey(to => to.BuyerId)
                   .OnDelete(DeleteBehavior.Restrict);  
        }
    }
}
