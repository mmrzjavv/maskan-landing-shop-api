using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Landing.Domain.Entities.Contact
{
    [Table("ContactRequests", Schema = "landing")]
    public class ContactRequests : BaseEntity
    {
        public string Name { get; set; }  = string.Empty;
        public string LastName { get; set; } =  string.Empty ;
        public string MobileNo { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsCheck { get; set; }
        public class ContactConfiguration : IEntityTypeConfiguration<ContactRequests>
        {
            public void Configure(EntityTypeBuilder<ContactRequests> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
                builder.Property(x => x.LastName).IsRequired().HasMaxLength(500);
                builder.Property(x => x.MobileNo).IsRequired().HasMaxLength(15);
                builder.Property(x => x.Email).HasMaxLength(200);
            }
        }
    }
}