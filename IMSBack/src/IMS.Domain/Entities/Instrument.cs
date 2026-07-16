using IMS.Domain.Shared;
using IMS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace IMS.Domain.Entities
{
    public class Instrument : BaseEntity
    {
        public NameVO Name { get; }
        public Department Department { get; }

        // TODO - BS - EFCore was not recognizing the backing field. Eventually remove this DataAnnotation
        //             and figure out how to get it to work with FluentAPI.
        [BackingField(nameof(_items))]
        public IReadOnlyList<Item> Items => _items;
        private List<Item> _items { get; set; }

        public Instrument() 
        {
            _items = new List<Item>();
        }
        public Instrument(Guid id, NameVO name, Department department, List<Item> items) : base(id)
        {
            Department = department;
            Name = name;
            if (items?.Count > 0)
            {
                _items = items;
            }
            else
            {
                _items = new List<Item>();
            }
        }
    }
}
