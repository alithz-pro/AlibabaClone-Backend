using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Configurations.AccountConfigurations
{
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.FirstName)
                   .IsRequired()
                   .HasMaxLength(63);

            builder.Property(p => p.LastName)
                   .IsRequired()
                   .HasMaxLength(63);

            builder.Property(p => p.IdNumber)
                   .IsRequired()
                   .IsUnicode(false)
                   .HasMaxLength(20);
            builder.HasIndex(p => p.IdNumber)
                   .IsUnique();

            builder.Property(p => p.PassportNumber)
                   .IsUnicode(false)
                   .HasMaxLength(20);

            builder.Property(p => p.PhoneNumber)
                   .IsRequired(false)
                   .IsUnicode(false)
                   .HasMaxLength(20);

            builder.Property(p => p.EnglishFirstName)
                   .IsUnicode(false)
                   .HasMaxLength(63);

            builder.Property(p => p.EnglishLastName)
                   .IsUnicode(false)
                   .HasMaxLength(63);

            builder.Property(p => p.EnglishLastName)
                   .IsUnicode(false)
                   .HasMaxLength(63);

            builder.Property(p => p.BirthDate)
                   .HasColumnType("date");

            builder.HasOne(p => p.Gender)
                   .WithMany()
                   .HasForeignKey(p => p.GenderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.CreatorAccount)
                   .WithMany(a => a.CreatedPeople)
                   .HasForeignKey(p => p.CreatorAccountId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
