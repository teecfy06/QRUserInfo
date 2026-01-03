using QRUserInfo.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QRUserInfo.Models
{
    [Table("QRCode")]
    public class QRCodeEntity
    {
        [Key]
        public int QrId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string QrData { get; set; }

        [Required]
        public byte[] QrImageBytes { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation property
        [ForeignKey(nameof(UserId))]
        public UserInfoEntity UserInfo { get; set; }
    }
}

