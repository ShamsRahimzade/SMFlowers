namespace SM_Flowers.Models
{
	public class Season
	{
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Product> Products { get; set; }

    }
}
