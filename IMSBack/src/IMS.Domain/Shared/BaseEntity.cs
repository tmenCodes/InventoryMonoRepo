namespace IMS.Domain.Shared
{
    public class BaseEntity
    {
        public Guid Id { get; private set; }
        public BaseEntity()
        {
            Id = Guid.NewGuid();
        }
        public BaseEntity(Guid id)
        {
            Id = id;
        }
    }
}
