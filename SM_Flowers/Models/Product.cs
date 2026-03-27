namespace SM_Flowers.Models
{
	public class Product
	{
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        //public string Image { get; set; }
        public List<ProductImage>? ProductImages { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int SeasonId { get; set; }
        public Season season { get; set; }
        public List<ProductColor> ProductColors { get; set; }
	}
}
