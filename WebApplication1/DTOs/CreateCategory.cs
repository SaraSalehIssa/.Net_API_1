using System.ComponentModel.DataAnnotations;
using WebApplication1.Models;

namespace WebApplication1.DTOs
{
    public class CreateCategory
    {
        [MinLength(5)]
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
