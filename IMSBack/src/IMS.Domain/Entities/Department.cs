using IMS.Domain.Events;
using IMS.Domain.Exceptions;
using IMS.Domain.Shared;
using IMS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace IMS.Domain.Entities
{
    public class Department : BaseEntity
    {        
        public NameVO Name { get; set; }
        public IReadOnlyList<Instrument> Instruments => _instruments;
        private List<Instrument> _instruments { get; set; } = new List<Instrument>();
        // TODO - BS - EFCore was not recognizing the backing field. Eventually remove this DataAnnotation
        //             and figure out how to get it to work with FluentAPI.
        [BackingField(nameof(_items))]
        public IReadOnlyList<Item> Items => _items;
        private List<Item> _items { get; set; } = new List<Item>();        
        public IReadOnlyList<Event> Events => _events;
        private List<Event> _events;
        public Department(NameVO name) : base()
        {
            Name = name;
            _instruments = new List<Instrument>();
            _items = new List<Item>();
            _events = new List<Event>();
        }

        public Department() 
        {
            _instruments = new List<Instrument>();
            _events = new List<Event>();
        }
        public Department(Guid id, NameVO name, List<Instrument> instruments, List<Item> items): base(id)
        {
            Name = name;
            _instruments = instruments;
            _items = items;
            _events = new List<Event>();
        }
        public void ApplyEvent(Event @event, out Item selectedItem)
        {
            switch (@event.Type)
            {
                case EItemEventTypes.ItemReceived:
                    ItemReceivedEventMetadata? itemReceivedMetadata;
                    itemReceivedMetadata = JsonSerializer.Deserialize<ItemReceivedEventMetadata>(@event.Metadata);

                    if (TryGetItemForMetadata(itemReceivedMetadata, out selectedItem) &&
                        IsValidMetadata(itemReceivedMetadata, selectedItem))
                    {
                        selectedItem.Quantity += itemReceivedMetadata!.Quantity;
                    }
                    break;
                case EItemEventTypes.ItemUsed:
                    ItemUsedEventMetadata? itemUsedMetadata;
                    itemUsedMetadata = JsonSerializer.Deserialize<ItemUsedEventMetadata>(@event.Metadata);

                    if (TryGetItemForMetadata(itemUsedMetadata, out selectedItem) &&
                        IsValidMetadata(itemUsedMetadata, selectedItem))
                    {
                        selectedItem.Quantity -= itemUsedMetadata!.Quantity;
                    }
                    break;
                case EItemEventTypes.ItemAdjusted:
                    ItemAdjustedEventMetadata? itemAdjustedMetadata;
                    itemAdjustedMetadata = JsonSerializer.Deserialize<ItemAdjustedEventMetadata>(@event.Metadata);

                    if (TryGetItemForMetadata(itemAdjustedMetadata, out selectedItem) &&
                        IsValidMetadata(itemAdjustedMetadata, selectedItem))
                    {
                        selectedItem.Quantity = itemAdjustedMetadata!.Quantity;
                    }
                    break;
                default:
                    throw new UnsupportedEventTypeException();
            }

            _events.Add(@event);
        }

        public void AddItem(Item item)
        {
            _items.Add(item);
        }

        private bool TryGetItemForMetadata(IEventMetadata? metadata, out Item foundItem)
        {
            foundItem = null;
            bool bItemExists = false;

            if (metadata is null) return bItemExists;
            
            try
            {
                foundItem = _items.First(i => i.Id == metadata.ItemId);
                bItemExists = true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }

            return bItemExists;
        }

        private bool IsValidMetadata(IEventMetadata? metadata, Item item)
        {
            switch(metadata)
            {
                case ItemUsedEventMetadata itemUsedMetadata:
                    if (item.Quantity - itemUsedMetadata.Quantity < 0) throw new NegativeItemQuantityException();
                    break;
                case ItemReceivedEventMetadata itemReceivedMetadata:                    
                    break;
                case ItemAdjustedEventMetadata itemAdjustedMetadata:
                    break;
                default:
                    break;
            }

            return true;
        }
    }
}
