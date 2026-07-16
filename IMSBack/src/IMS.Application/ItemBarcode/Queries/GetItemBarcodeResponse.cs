namespace IMS.Application.ItemBarcode.Queries
{
    public readonly record struct GetItemBarcodeResponse(byte[] Barcode, string fileName);
}
