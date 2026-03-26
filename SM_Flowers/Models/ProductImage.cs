namespace SM_Flowers.Models
{
    public class ProductImage
    {
        public int Id { get; set; }
        public string URL { get; set; }
        public bool? IsPrimary { get; set; }
        public int ProductId { get; set; }
        public Product product { get; set; }
    }
}
