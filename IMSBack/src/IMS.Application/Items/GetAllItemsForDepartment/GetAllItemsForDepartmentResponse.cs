namespace IMS.Application.Items
{
    public readonly record struct GetAllItemsForDepartmentResponse(IReadOnlyList<ItemDTO> Items);
}
