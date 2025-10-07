using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WorkManagementSystem.Shared.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public string JobTitle { get; set; } = "";

        public string? Skills { get; set; }

        public string? ProfilePictureUrl { get; set; }


        public ICollection<TaskItem>? Tasks { get; set; }
        public ICollection<Project>? ProjectsOwned { get; set; }
    }
}