using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class CreateProduct
    {
        [MinLength(5)]
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}
