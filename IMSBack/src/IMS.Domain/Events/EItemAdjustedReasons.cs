namespace IMS.Domain.Events
{
    public enum EItemAdjustedReasons
    {
        ItemFound = 1,
        ItemLostInLab = 2,
        ItemBrokenInLab = 3,
        ItemExpired = 4,
        ManufacturingDefect = 5,
        ShippingError = 6,
        ConsistentQAFailures = 7
    }
}
