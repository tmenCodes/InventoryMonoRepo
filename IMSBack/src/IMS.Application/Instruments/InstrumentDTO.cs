using IMS.Application.Items;

namespace IMS.Application.Instruments
{
    public class InstrumentDTO
    {
        public string TechnicalName { get; }
        public string DisplayName { get; }
        public IReadOnlyList<ItemDTO> Items { get; }
        public Guid Id { get; }
        public InstrumentDTO(string technicalName, string displayName, List<ItemDTO> items, Guid id)
        {
            Id = id;
            TechnicalName = technicalName;
            DisplayName = displayName;
            Items = Items;
        }
    }
}
