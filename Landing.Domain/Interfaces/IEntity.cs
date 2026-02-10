namespace Landing.Domain.Interfaces;
public interface IEntity
{
    Guid Id { get; set; }
    DateTime CreateDate { get; set; }
    DateTime? ModifyDate { get; set; }
}