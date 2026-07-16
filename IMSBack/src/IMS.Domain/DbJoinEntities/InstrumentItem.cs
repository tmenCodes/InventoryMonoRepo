using IMS.Domain.Entities;

namespace IMS.Domain.DbJoinEntities
{
    // TODO - BS - Join entities are required by EF Core for creating many-to-many relationships.
    //             We need a way around this since these classes pollute the domain by leaking
    //             infrastructure concerns inside.
    public class InstrumentItem
    {
        public Guid InstrumentId { get; set; }
        public Instrument Instrument { get; set; }
        public Guid ItemId { get; set; }
        public Item Item { get; set; }
    }
}
