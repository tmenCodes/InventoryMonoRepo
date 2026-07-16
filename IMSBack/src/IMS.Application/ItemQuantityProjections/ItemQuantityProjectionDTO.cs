namespace IMS.Application.ItemQuantityProjections
{
    public class ItemQuantityProjectionDTO
    {
        public Guid ItemId { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public string LotNumber { get; set; }
        public bool IsCurrent { get; set; }
        public bool IsNew { get; set; }
        public int WarningThreshold { get; set; }
        public int CriticalThreshold { get; set; }
        public int CountPerShippingBox { get; set; }
        public DateTimeOffset? Expiration { get; set; }
        public string DepartmentName { get; set; }
        public Guid DepartmentId { get; set; }
        public int CurrentQuantity { get; set; }
        public DateTimeOffset? LastUsed { get; set; }
        public DateTimeOffset? LastReceived { get; set; }
        public bool IsDeactive => IsNew == false && IsCurrent == false;

        public ItemQuantityProjectionDTO() { }
        public ItemQuantityProjectionDTO(Guid id,
                                       string displayName,
                                       string description,
                                       string lotNumber,
                                       bool isCurrent,
                                       bool isNew,
                                       int warningThreshold,
                                       int criticalThreshold,
                                       int countPerShippingBox,
                                       string departmentName,
                                       Guid departmentId,
                                       int currentQuantity,
                                       DateTimeOffset? expiration = null,
                                       DateTimeOffset? lastUsed = null,
                                       DateTimeOffset? lastReceived = null)
        {
            ItemId = id;
            DisplayName = displayName;
            Description = description;
            LotNumber = lotNumber;
            IsCurrent = isCurrent;
            IsNew = isNew;
            WarningThreshold = warningThreshold;
            CriticalThreshold = criticalThreshold;
            CountPerShippingBox = countPerShippingBox;
            Expiration = expiration;
            DepartmentName = departmentName;
            DepartmentId = departmentId;
            CurrentQuantity = currentQuantity;
            LastUsed = lastUsed;
            LastReceived = lastReceived;
        }
    }
}
