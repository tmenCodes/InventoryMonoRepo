using IMS.Domain.Shared;

namespace IMS.Application.Projections
{
    public class ItemQuantityProjection : IBaseProjection, IDeactivatable
    {
        public Guid ItemId { get; set;  }
        public string DisplayName { get; }
        public string Description { get; }
        public string LotNumber { get; }
        public bool IsCurrent { get; set;  }
        public bool IsNew { get; set;  }
        public int WarningThreshold { get; set;  }
        public int CriticalThreshold { get; set;  }
        public int CountPerShippingBox { get; set;  }
        public DateTime? Expiration { get; }
        public string DepartmentName { get; }
        public Guid DepartmentId { get; set;  }
        public int CurrentQuantity { get; set; }
        public DateTimeOffset? LastUsed { get; set; }
        public DateTimeOffset? LastReceived { get; set; }
        public bool IsDeactive => IsNew == false && IsCurrent == false;

        public ItemQuantityProjection() { }
        public ItemQuantityProjection( Guid id,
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
                                       DateTime? expiration = null,
                                       DateTime? lastUsed = null,
                                       DateTime? lastReceived = null )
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
