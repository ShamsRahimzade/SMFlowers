using System.ComponentModel.DataAnnotations.Schema;

namespace SM_Flowers.Models
{
	public class Slide
	{
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
        [NotMapped]
        public IFormFile photo { get; set; }
    }
}
