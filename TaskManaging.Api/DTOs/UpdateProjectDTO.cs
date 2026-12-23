using System.ComponentModel.DataAnnotations;

namespace TaskManaging.Api.DTOs
{
    public class UpdateProjectDTO
    {

        [MaxLength(100)]
        public string? Name { get; set; }

        public string? Description { get; set; }
    }
}
