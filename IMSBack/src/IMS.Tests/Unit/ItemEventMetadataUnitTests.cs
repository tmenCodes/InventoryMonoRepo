using FluentAssertions;
using IMS.Domain.Events;
using IMS.Domain.Exceptions;
using NUnit.Framework;
using System;

namespace IMS.Tests.Unit
{
    [TestFixture]
    public class ItemEventMetadataUnitTests
    {
        private Guid ITEM_GUID;
        private int NEGATIVE_ITEM_QUANTITY;

        [SetUp]
        public void Init()
        {
            ITEM_GUID = Guid.NewGuid();
            NEGATIVE_ITEM_QUANTITY = -1;
        }

        [Test]
        public void ItemReceivedEvent_Negative_Quantity_Throws_Exception()
        {
            Action setQuantityThroughConstructor = () => new ItemReceivedEventMetadata(ITEM_GUID, NEGATIVE_ITEM_QUANTITY);
            Action setQuantityThroughSetter = () =>
            {
                ItemReceivedEventMetadata metadata = new();
                metadata.ItemId = ITEM_GUID;
                metadata.Quantity = NEGATIVE_ITEM_QUANTITY;
            };

            setQuantityThroughConstructor.Should().ThrowExactly<NegativeOrZeroItemEventMetadataQuantityException>();
            setQuantityThroughSetter.Should().ThrowExactly<NegativeOrZeroItemEventMetadataQuantityException>();
        }

        [Test]
        public void ItemUsedEvent_Negative_Quantity_Throws_Exception()
        {
            Action setQuantityThroughConstructor = () => new ItemUsedEventMetadata(ITEM_GUID, NEGATIVE_ITEM_QUANTITY);
            Action setQuantityThroughSetter = () =>
            {
                ItemUsedEventMetadata metadata = new();
                metadata.ItemId = ITEM_GUID;
                metadata.Quantity = NEGATIVE_ITEM_QUANTITY;
            };

            setQuantityThroughConstructor.Should().ThrowExactly<NegativeOrZeroItemEventMetadataQuantityException>();
            setQuantityThroughSetter.Should().ThrowExactly<NegativeOrZeroItemEventMetadataQuantityException>();
        }

        [Test]
        public void ItemAdjustedEvent_Negative_Quantity_Throws_Exception()
        {
            Action setQuantityThroughConstructor = () => new ItemAdjustedEventMetadata(ITEM_GUID, NEGATIVE_ITEM_QUANTITY, EItemAdjustedReasons.ShippingError);
            Action setQuantityThroughSetter = () =>
            {
                ItemAdjustedEventMetadata metadata = new();
                metadata.ItemId = ITEM_GUID;
                metadata.Quantity = NEGATIVE_ITEM_QUANTITY;
            };

            setQuantityThroughConstructor.Should().ThrowExactly<NegativeOrZeroItemEventMetadataQuantityException>();
            setQuantityThroughSetter.Should().ThrowExactly<NegativeOrZeroItemEventMetadataQuantityException>();
        }
    }
}
