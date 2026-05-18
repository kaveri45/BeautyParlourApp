using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BeautyParlourApp.Models
{
    public class Users
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [StringLength(256)]
        public string PasswordHash { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public int RoleId { get; set; }

        [StringLength(50)]
        public string RequestedRole { get; set; }

        [Required]
        public bool IsApproved { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

    }
}
