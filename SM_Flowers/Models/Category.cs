using System.ComponentModel.DataAnnotations;

namespace SM_Flowers.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Ad Mutleq daxil edilmelidir")]
        [MaxLength(30,ErrorMessage ="Ad uzunlugu yanlishdir")]
        public string Name { get; set; }
        public List<Product>? products { get; set; }
    }
}
