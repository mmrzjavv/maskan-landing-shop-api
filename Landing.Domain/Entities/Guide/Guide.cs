using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Accounting.Users;
using Landing.Domain.Entities.Base;
namespace Landing.Domain.Entities.Guide;
[Table("Guide", Schema = "landing")]
public class Guide : BaseEntity
{
    [Required][MaxLength(1000)]
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}