using IMS.Domain.Entities;

namespace IMS.Application.Contracts.Services
{
    public interface IBarcodeGenerator
    {
        byte[] GenerateBarcode(string eventsURL, Item item);
    }
}
