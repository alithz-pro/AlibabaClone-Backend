using AlibabaClone.Domain.Aggregates.TransactionAggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Configurations.TransactionConfigurations
{
    public class TransactionTypeConfiguration : IEntityTypeConfiguration<TransactionType>
    {
        public void Configure(EntityTypeBuilder<TransactionType> builder)
        {
            builder.HasKey(tt => tt.Id);
            builder.Property(tt => tt.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(tt => tt.Title)
                   .IsRequired()
                   .HasMaxLength(64);
            builder.HasIndex(tt => tt.Title)
                   .IsUnique();
        }
    }
}
