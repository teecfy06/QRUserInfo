using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QRUserInfo.Models
{
    [Table("UserInfo")]
    public class UserInfoEntity
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [MaxLength(20)]
        public string Gender { get; set; }

        [MaxLength(100)]
        public string FatherName { get; set; }

        [MaxLength(100)]
        public string MotherName { get; set; }

        [Required]
        [MaxLength(50)]
        public string Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required]
        public long PhoneNumber { get; set; }

        [Required]
        [MaxLength(300)]
        public string Address { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation property
        public ICollection<QRCodeEntity> QRCodes { get; set; }
    }
}
