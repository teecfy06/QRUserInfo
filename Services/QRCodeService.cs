using System;
using System.Collections.Generic;
using System.Text;
using QRCoder;
using QRUserInfo.Models;

namespace QRUserInfo.Services
{
    public class QRCodeService
    {
        //QR generation logic
        public Bitmap GenerateQrCode(string qrData)
        {
            QRCodeGenerator generator = new QRCodeGenerator();
            QRCodeData qrCodeData = generator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode=new QRCode(qrCodeData);
            Bitmap qrImage = qrCode.GetGraphic(20);
            return qrImage;
        }
        public string SerializeUserInfo(UserInfo userInfo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"Name={userInfo.Name};");
            sb.Append($"DOB={userInfo.DateOfBirth};");
            sb.Append($"Gender={userInfo.Gender};");
            if(!string.IsNullOrWhiteSpace(userInfo.FatherName))
                sb.Append($"Father={userInfo.FatherName};");
            if (!string.IsNullOrWhiteSpace(userInfo.MotherName))
                sb.Append($"Mother={userInfo.MotherName};");
            sb.Append($"ID={userInfo.Id};");
            sb.Append($"Email={userInfo.Email};");
            sb.Append($"Phone={userInfo.PhoneNumber};");
            sb.Append($"Address={userInfo.Address};");
            return sb.ToString();

        }
    }
}
