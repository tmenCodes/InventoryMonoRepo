namespace IMS.Application.Items
{
    public class ItemDTO
    {
        public string TechnicalName { get; }
        public string DisplayName { get; }
        public string Description { get; }
        public string LotNumber { get; }
        public bool IsCurrent { get; }
        public bool IsNew { get; }
        public int Warning { get; }
        public int Critical { get; }
        public int CountPerShippingBox { get; }
        public DateTime? ExpirationDate { get; }
        public Guid Id { get; }

        public ItemDTO( string technicalName, 
                        string displayName, 
                        string description, 
                        string lotNumber, 
                        bool isCurrent, 
                        bool isNew, 
                        int warning, 
                        int critical, 
                        int countPerShippingBox, 
                        DateTime? expirationDate,
                        Guid id)
        {
            TechnicalName = technicalName;
            DisplayName = displayName;
            Description = description;
            LotNumber = lotNumber;
            IsCurrent = isCurrent;
            IsNew = isNew;
            Warning = warning;
            Critical = critical;
            CountPerShippingBox = countPerShippingBox;
            ExpirationDate = expirationDate;
            Id = id;
        }
    }
}
