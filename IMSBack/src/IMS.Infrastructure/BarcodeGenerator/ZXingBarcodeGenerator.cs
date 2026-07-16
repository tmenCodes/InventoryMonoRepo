using IMS.Application.Contracts.Services;
using IMS.Domain.Entities;
using System.Drawing;
using System.Text.Json;
using ZXing;
using ZXing.CoreCompat.System.Drawing;
using ZXing.QrCode;

namespace IMS.Infrastructure.BarcodeGenerator
{
    public class ZXingBarcodeGenerator : IBarcodeGenerator
    {
        private const string CHARSET = "UTF-8";
        private const int WIDTH = 150;
        private const int HEIGHT = 150;
        private const int MARGIN = 5;
        private const string NA_VALUE = "N/A";

        public byte[] GenerateBarcode(string eventsURL, Item item)
        {
            QrCodeEncodingOptions encodingOptions;
            BarcodeWriter barcodeWriter;
            MemoryStream encodedStream;
            Bitmap bitmap;
            BarcodeDataDTO barcodeData;
            string expirationDate;
            string barcodeText;

            encodedStream = new MemoryStream();
            encodingOptions = new QrCodeEncodingOptions
            {
                DisableECI = true,
                CharacterSet = CHARSET,
                Width = WIDTH,
                Height = HEIGHT,
                Margin = MARGIN
            };
            
            barcodeWriter = new BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE,
                Options = encodingOptions
            };

            expirationDate = item.ExpirationDate?.ToShortDateString() ?? NA_VALUE;
            barcodeData = new BarcodeDataDTO
            {
                URL = eventsURL,
                ItemId = item.Id,
                DisplayName = item.Name.Display,
                Description = item.Description,
                LotNumber = item.LotNumber.LotNumber,
                CriticalThreshold = item.Par.Critical,
                WarningThreshold = item.Par.Warning,
                CountPerShippingBox = item.CountPerShippingBox,
                Expiration = expirationDate
            };
            barcodeText = JsonSerializer.Serialize(barcodeData);

            bitmap = barcodeWriter.Write(barcodeText);            
            bitmap.Save(encodedStream, System.Drawing.Imaging.ImageFormat.Png);
            return encodedStream.ToArray();
        }
    }
}
