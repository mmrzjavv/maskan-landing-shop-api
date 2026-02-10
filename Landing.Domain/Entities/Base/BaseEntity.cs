using System.ComponentModel.DataAnnotations.Schema;
namespace Landing.Domain.Entities.Base
{
    public class BaseEntity
    {
        private Guid _id;
        public Guid Id
        {
            get => _id;
            set => _id = value == Guid.Empty ? Guid.NewGuid() : value;
        }
        // [Column(TypeName = "datetime2")]
        public DateTime CreateDate { get; set; }
        // [Column(TypeName = "datetime2")]
        public DateTime? ModifyDate { get; set; }
        public BaseEntity()
        {
            _id = Guid.Empty;
            CreateDate = DateTime.UtcNow;
        }
        public BaseEntity(Guid id, DateTime? createDate = null)
        {
            _id = id == Guid.Empty ? Guid.NewGuid() : id;
            CreateDate = createDate.HasValue ? DateTime.SpecifyKind(createDate.Value, DateTimeKind.Utc) : DateTime.UtcNow;
        }
    }
}