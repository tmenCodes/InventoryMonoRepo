using IMS.Application.Projections;

namespace IMS.Application.ItemNotificationProjections
{
    public readonly record struct ItemNotificationProjectionDTO
    {
        public Guid DepartmentId { get; init; }
        public Guid ItemId { get; init; }
        public string DisplayName { get; init; }
        public string LotNumber { get; init; }
        public bool IsCurrent { get; init; }
        public bool IsNew { get; init; }
        public bool IsDeactive { get; init; }
        public int Warning { get; init; }
        public int Critical { get; init; }
        public DateTimeOffset? Expiration { get; init; }
        public ENotificationTypes NotificationType { get; init; }
        public string NotificationPreviewMessage { get; init; }
        public string NotificationFullMessage { get; init; }

        public ItemNotificationProjectionDTO(Guid departmentId,
                                             Guid itemId,
                                             string displayName,
                                             string lotNumber,
                                             bool isCurrent,
                                             bool isNew,
                                             bool isDeactive,
                                             int warning,
                                             int critical,
                                             DateTimeOffset? expiration,
                                             ENotificationTypes notificationType,
                                             string notificationPreviewMessage,
                                             string notificationFullMessage)
        {
            DepartmentId = departmentId;
            ItemId = itemId;
            DisplayName = displayName;
            LotNumber = lotNumber;
            IsCurrent = isCurrent;
            IsNew = isNew;
            IsDeactive = isDeactive;
            Warning = warning;
            Critical = critical;
            Expiration = expiration;
            NotificationType = notificationType;
            NotificationPreviewMessage = notificationPreviewMessage;    
            NotificationFullMessage = notificationFullMessage;
        }
    }
}
