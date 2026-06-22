using System.ComponentModel.DataAnnotations;

namespace AbronalPlatform11.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        public required string Description { get; set; }

        public DateTime StartDate { get; set; }

        public required string Status { get; set; }

        // የተጠቃሚው ስም (AssignedTo) ተጨመረ
        public string? AssignedTo { get; set; }
    }
}