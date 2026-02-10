namespace Landing.Application.Common.Models;
public class BaseDto
{
    public Guid Id { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime? ModifyDate { get; set; }
}
public record BaseDtoRecord
{
    public Guid? Id { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? ModifyDate { get; set; }
}
public class BaseSearchDto
{
    public Guid? Id { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? ModifyDate { get; set; }
}
public record BaseSearchDtoRecord
{
    public Guid? Id { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? ModifyDate { get; set; }
}