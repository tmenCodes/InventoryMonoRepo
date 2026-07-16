namespace IMS.Application.ItemNotificationProjections.Queries
{
    public readonly record struct GetItemNotificationProjectionsByDepartmentIdResponse(IReadOnlyList<ItemNotificationProjectionDTO> ItemNotificationProjections);
}
