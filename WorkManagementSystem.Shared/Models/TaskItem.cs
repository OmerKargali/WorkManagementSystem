using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WorkManagementSystem.Shared.Models
{
    public class TaskItem
    {
        [Key]
        public int TaskItemId { get; set; }

        [Required]
        public string Title { get; set; } = "";

        public string? Description { get; set; }

        [Required]
        public int CompletionPercentage { get; set; } = 0;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        public int? AssignedUserId { get; set; }
        public User? AssignedUser { get; set; }

        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public ICollection<Comment>? Comments { get; set; }
    }
}