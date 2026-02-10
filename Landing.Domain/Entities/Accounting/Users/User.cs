using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Landing.Domain.Entities.Magazines.Magazine;
using Landing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Landing.Domain.Entities.Accounting.Users
{
    [Table("User", Schema = "landing")]
    public class User : BaseEntity
    {
        public string Name { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string MobileNo { get; init; } = string.Empty;
        public string Username { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public bool Active { get; init; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiration { get; set; }
        public UserRole UserRole { get; set; }
        public ICollection<Faq.Faq> Faqes { get; init; } = [];
        public ICollection<Job.Jobs.Job> Jobs { get; init; } = [];
        public ICollection<Magazine> Newses { get; init; } = [];
        public ICollection<Multimedia.Multimedia> MultiMedia { get; init; } = [];
        public ICollection<Guide.Guide> Guide { get; set; } = [];
        public class UsersConfiguration : IEntityTypeConfiguration<User>
        {
            public void Configure(EntityTypeBuilder<User> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Name).IsRequired().HasMaxLength(150);
                builder.Property(x => x.LastName).IsRequired().HasMaxLength(200);
                builder.Property(x => x.MobileNo).IsRequired().HasMaxLength(13);
                builder.Property(x => x.Username).IsRequired().HasMaxLength(50);
                builder.Property(x => x.Password).IsRequired();
                builder.Property(X => X.Active).IsRequired();
                builder.HasMany(x => x.Faqes).WithOne(x => x.User).HasForeignKey(x => x.UserId);
                builder.HasMany(x => x.Jobs).WithOne(x => x.User)
                    .HasForeignKey(x => x.UserId) ;
                builder.HasMany(x => x.Newses).WithOne(x => x.User)
                    .HasForeignKey(x => x.UserId) ;
                builder.HasMany(x => x.MultiMedia).WithOne(x => x.User).HasForeignKey(x => x.UserId);
                builder.HasMany(x => x.Guide).WithOne(x => x.User).HasForeignKey(x => x.UserId);
            }
        }
    }
}