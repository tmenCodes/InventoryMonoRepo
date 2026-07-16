namespace IMS.Infrastructure.BarcodeGenerator
{
    public readonly record struct BarcodeDataDTO
    {
        public string URL { get; init; }
        public Guid ItemId { get; init; }
        public string DisplayName { get; init; }
        public string Description { get; init; }
        public string LotNumber { get; init; }
        public int CriticalThreshold { get; init; }
        public int WarningThreshold { get; init; }
        public int CountPerShippingBox { get; init; }
        public string Expiration { get; init; }
    }
}
