namespace IMS.Application.Projections
{
    public class ItemNotificationProjection : IBaseProjection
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
    }
}
