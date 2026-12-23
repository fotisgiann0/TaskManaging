using System.ComponentModel.DataAnnotations;

namespace TaskManaging.Api.DTOs
{
    public class CreateProjectDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
