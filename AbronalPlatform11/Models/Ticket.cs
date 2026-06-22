using System.ComponentModel.DataAnnotations;

namespace AbronalPlatform11.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        public required string Subject { get; set; }

        public string? Details { get; set; }

        public string? Priority { get; set; }

        public string? Status { get; set; }

        // ይህ ነው ለተጠቃሚው የሚመደብበት አምድ
        public string? AssignedTo { get; set; }
    }
}