using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mushka.Legacy.Domain.Entities;

namespace Mushka.Legacy.Infrastructure.DataAccess.Database.Configurations
{
    internal class ContactPersonConfig : IEntityTypeConfiguration<ContactPerson>
    {
        public void Configure(EntityTypeBuilder<ContactPerson> builder)
        {
            builder.ToTable("ContactPersons");

            builder
                .Property(cp => cp.Id)
                .HasColumnName("Id");

            builder.HasKey(cp => cp.Id);

            builder
                .Property(cp => cp.Name)
                .HasColumnName("Name")
                .HasMaxLength(255)
                .IsRequired();
            
            builder
                .Property(cp => cp.Email)
                .HasColumnName("Email")
                .HasMaxLength(255);

            builder
                .Property(cp => cp.Phones)
                .HasColumnName("Phones")
                .HasMaxLength(255);
        }
    }
}