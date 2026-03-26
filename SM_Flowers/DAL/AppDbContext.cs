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
	}
}
