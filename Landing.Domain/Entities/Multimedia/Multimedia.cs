using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Accounting.Users;
using Landing.Domain.Entities.Base;
namespace Landing.Domain.Entities.Multimedia;
[Table("Multimedia" , Schema = "landing")]
public class Multimedia : BaseEntity
{
    [Required][MaxLength(200)] public string VideoName { get; set; } = string.Empty;
    [Required][MaxLength(200)][DefaultValue("thumbnail.png")] public string Thumbnail { get; set; } = string.Empty;
    [Required(AllowEmptyStrings = false, ErrorMessage = "توضیحات ویدیو اجباری میباشد")]
    public string Description { get; set; } = string.Empty;
    #region Relation
    public User User { get; set; } = null!;
    public Guid UserId { get; set; }
    #endregion
}