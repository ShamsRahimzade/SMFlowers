using Microsoft.EntityFrameworkCore;
using SM_Flowers.Models;

namespace SM_Flowers.DAL
{
	public class AppDbContext:DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{

		}
		public DbSet<Slide> Slides { get; set; }
		public DbSet<Product> products { get; set; }
		public DbSet<ProductImage> productImages { get; set; }
		public DbSet<Color> Colors { get; set; }
        public DbSet<Season> Seasons { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<ProductColor> ProductColors { get; set; }

	}
}
