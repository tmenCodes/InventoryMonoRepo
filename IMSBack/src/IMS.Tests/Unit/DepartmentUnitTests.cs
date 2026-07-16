using FluentAssertions;
using IMS.Domain.Entities;
using IMS.Domain.Events;
using IMS.Domain.Exceptions;
using IMS.Domain.ValueObjects;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace IMS.Tests.Unit
{
    [TestFixture]
    public class DepartmentUnitTests
    {
        private const string DEPARTMENT_ID = "1a7ed073-9b56-43ce-b099-cdbfcb0708bf";
        private const string ITEM_ID = "9624de40-3070-4a25-aaae-51c65d2580e2";
        private const string ITEM_NAME = "testItem";
        private const string DESCRIPTION = "test description";
        private const string lotNumber = "AAA-BBB-CCC";
        private const int COUNT_PER_SHIPPING_BOX = 25;
        private const int WARNING = 10;
        private const int CRITICAL = 5;        
        private const string DEPARTMENT_NAME = "testDepartment";
        const int QUANTITY_TO_INCREASE = 117;
        const int QUANTITY_TO_DECREASE = 23;
        const int QUANTITY_TO_ADJUST = 219;

        private Department _department;
        private Item _item;
        private Event _itemUsedEvent;
        private Event _itemRecievedEvent;
        private Event _itemAdjustedEvent;
        private Guid _departmentGuid;
        private Guid _itemGuid;

        [SetUp]
        public void Init()
        {
            
            JsonDocument serializedItemReceivedMetadata;
            ItemReceivedEventMetadata itemReceivedMetadata;                        
            JsonDocument serializedItemUsedMetadata;
            ItemUsedEventMetadata itemUsedMetadata;
            JsonDocument serializedItemAdjustedMetadata;
            ItemAdjustedEventMetadata itemAdjustedMetadata;

            _departmentGuid = Guid.Parse(DEPARTMENT_ID);
            _itemGuid = Guid.Parse(ITEM_ID);

            itemReceivedMetadata = new ItemReceivedEventMetadata { ItemId = _itemGuid, Quantity = QUANTITY_TO_INCREASE };
            serializedItemReceivedMetadata = JsonSerializer.SerializeToDocument(itemReceivedMetadata);
            _itemRecievedEvent = new(_departmentGuid, EItemEventTypes.ItemReceived, serializedItemReceivedMetadata);

            itemUsedMetadata = new ItemUsedEventMetadata { ItemId = _itemGuid, Quantity = QUANTITY_TO_DECREASE };
            serializedItemUsedMetadata = JsonSerializer.SerializeToDocument(itemUsedMetadata);
            _itemUsedEvent = new(_departmentGuid, EItemEventTypes.ItemUsed, serializedItemUsedMetadata);

            itemAdjustedMetadata = new ItemAdjustedEventMetadata { ItemId = _itemGuid, Quantity = QUANTITY_TO_ADJUST, Reason = EItemAdjustedReasons.ManufacturingDefect };
            serializedItemAdjustedMetadata = JsonSerializer.SerializeToDocument(itemAdjustedMetadata);
            _itemAdjustedEvent = new(_departmentGuid, EItemEventTypes.ItemAdjusted, serializedItemAdjustedMetadata);            

            _item = new Item(_itemGuid,
                             new NameVO(ITEM_NAME, ITEM_NAME),
                             DESCRIPTION,
                             new LotNumberVO(lotNumber, true, true),
                             new ParVO(WARNING, CRITICAL),
                             COUNT_PER_SHIPPING_BOX,
                             null,
                             new List<Instrument>(),
                             new Department());

            _department = new(_departmentGuid,
                              new NameVO(DEPARTMENT_NAME, DEPARTMENT_NAME),
                              new List<Instrument>(),
                              new List<Item> { _item });
        }

        [Test]
        public void No_Quantity_Changes_If_Invalid_ItemId_Found_In_Metadata()
        {
            const int QUANTITY_TO_INCREASE = 100;
            const int ZERO = 0;
            JsonDocument serializedMetadata;
            ItemReceivedEventMetadata metadata;
            Item selectedItem;
            Event newEvent;
            List<Event> events;

            metadata = new ItemReceivedEventMetadata { ItemId = Guid.NewGuid(), Quantity = QUANTITY_TO_INCREASE };
            serializedMetadata = JsonSerializer.SerializeToDocument(metadata);
            newEvent = new(_departmentGuid, EItemEventTypes.ItemReceived, serializedMetadata);
            events = new List<Event> { newEvent };

            foreach (Event @event in events)
            {
                _department.ApplyEvent(@event, out selectedItem);
            }

            _item.Quantity.Should().Be(ZERO);
        }        

        [Test]
        public void Updating_Item_Quantity_To_Negative_Value_Throws_Exception()
        {
            Item selectedItem;            
            Action act = () => _department.ApplyEvent(_itemUsedEvent, out selectedItem);

            act.Should().ThrowExactly<NegativeItemQuantityException>();
        }

        [Test]
        public void Item_Quantity_Increases_If_Valid_ItemReceivedEvent_Is_Applied()
        {
            List<Event> events = new List<Event> { _itemRecievedEvent };
            Item selectedItem;

            foreach (Event @event in events)
            {
                _department.ApplyEvent(@event, out selectedItem);
            }

            _item.Quantity.Should().Be(QUANTITY_TO_INCREASE);
        }

        [Test]
        public void Item_Quantity_Decreases_If_Valid_ItemUsedEvent_Is_Applied()
        {
            List<Event> events = new List<Event> { _itemRecievedEvent, _itemUsedEvent };
            Item selectedItem;

            foreach (Event @event in events)
            {
                _department.ApplyEvent(@event, out selectedItem);
            }

            _item.Quantity.Should().Be(QUANTITY_TO_INCREASE - QUANTITY_TO_DECREASE);
        }

        [Test]
        public void Item_Quantity_Changes_If_Valid_ItemAdjustEvent_Is_Applied()
        {
            List<Event> events = new List<Event> { _itemAdjustedEvent };
            Item selectedItem;

            foreach (Event @event in events)
            {
                _department.ApplyEvent(@event, out selectedItem);
            }

            _item.Quantity.Should().Be(QUANTITY_TO_ADJUST);
        }
    }
}
