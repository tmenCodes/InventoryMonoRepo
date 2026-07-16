namespace IMS.Application.ItemQuantityProjections.Queries
{
    public readonly record struct GetItemQuantityProjectionsByDepartmentIdResponse(IReadOnlyList<ItemQuantityProjectionDTO> ItemQuantityProjections);
}
