using System.Drawing;
using IMS.Application.Contracts.Services;
using IMS.Domain.Entities;
using System.Text.Json;


using ZXing.QrCode;
using ZXing;
using ZXing.SkiaSharp;
using SkiaSharp;
using System.Drawing.Imaging;


namespace IMS.Infrastructure.BarcodeGenerator
{
    public class ZXingNewBarcodeGenerator : IBarcodeGenerator
    {
        private const string CHARSET = "UTF-8";
        private const int WIDTH = 300;
        private const int HEIGHT = 300;
        private const int MARGIN = 0;
        private const string NA_VALUE = "N/A";
        public byte[] GenerateBarcode(string eventsURL, Item item)
        {
            string expirationDate = item.ExpirationDate?.ToShortDateString() ?? NA_VALUE;

            var barcodeData = new BarcodeDataDTO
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

            string barcodeText = JsonSerializer.Serialize(barcodeData);

            var qrWriter = new BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new QrCodeEncodingOptions
                {
                    DisableECI = true,
                    CharacterSet = CHARSET,
                    Width = WIDTH,
                    Height = HEIGHT,
                    Margin = MARGIN
                }
            };

            // Generate QR code bitmap
            using SKBitmap bitmap = qrWriter.Write(barcodeText);

            // Convert bitmap to PNG bytes
            using SKImage image = SKImage.FromBitmap(bitmap);
            using SKData encodedImage = image.Encode(SKEncodedImageFormat.Png, 100);

            return encodedImage.ToArray();
        }


//         public byte[] GenerateBarcode(string eventsURL, Item item)
//         {
//           //  QrCodeEncodingOptions encodingOptions;
//           //  BarcodeWriter barcodeWriter;
//             MemoryStream encodedStream;
//             BarcodeDataDTO barcodeData;
//             string expirationDate;
//             string barcodeText;
//
//             encodedStream = new MemoryStream();
//
//             //properties of the barcode 
//             //encodingOptions = new QrCodeEncodingOptions
//             //{
//             //    DisableECI = true,
//             //    CharacterSet = CHARSET,
//             //    Width = WIDTH,
//             //    Height = HEIGHT,
//             //    Margin = MARGIN
//             //};
//
//             //barcodeWriter = new BarcodeWriter
//             //{
//             //    Format = BarcodeFormat.QR_CODE,
//             //    Options = encodingOptions
//             //};
//             //the actual barcode data
//             expirationDate = item.ExpirationDate?.ToShortDateString() ?? NA_VALUE;
//             barcodeData = new BarcodeDataDTO
//             {
//                 URL = eventsURL,
//                 ItemId = item.Id,
//                 DisplayName = item.Name.Display,
//                 Description = item.Description,
//                 LotNumber = item.LotNumber.LotNumber,
//                 CriticalThreshold = item.Par.Critical,
//                 WarningThreshold = item.Par.Warning,
//                 CountPerShippingBox = item.CountPerShippingBox,
//                 Expiration = expirationDate
//             };
//             BarcodeWriter qrWriter = new()
//             {
//                 Format = BarcodeFormat.QR_CODE,
//                 Options = new QrCodeEncodingOptions
//                 {
//                     
//                     DisableECI = true,
//                     CharacterSet = CHARSET,
//                     Width = WIDTH,
//                     Height = HEIGHT,
//                     Margin = MARGIN
//                 },
//             };
//             
//             //saving as a bitmap
//             barcodeText = JsonSerializer.Serialize(barcodeData);
//             // bitmap = barcodeWriter.Write(barcodeText);
//             // bitmap.Save(encodedStream, System.Drawing.Imaging.ImageFormat.Png);
//             SKBitmap bitmap = new SKBitmap();
// //now contains valid bitmap datea 
//             bitmap = qrWriter.Write(barcodeText);
//
//
//
//             using MemoryStream memory = new MemoryStream();
//
//             
//             using SKImage image = SKImage.FromBitmap(bitmap);
//          //   using var encodedImage = image.Encode();
//            
//             //save image as a memory stream for the frontend????
//            // encodedImage.SaveTo(memory);
//
//
//            //    using SKData encoded = skImage.Encode(SKEncodedImageFormat.Png, 100);
//            //   var imageData = Convert.ToBase64String(encoded.AsSpan());
//
//            
//            //this probably isn't correct 
//      //       return memory.ToArray();
//             
//      
//             using SKData encodedImage = image.Encode(SKEncodedImageFormat.Png, 100);
//
//             byte[] bytes = encodedImage.ToArray();
//             return bytes;
//
//
//
//           //  return encodedStream.ToArray();
//         }
    }
}
