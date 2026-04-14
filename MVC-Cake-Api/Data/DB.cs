using Microsoft.EntityFrameworkCore;
using MVC_Cake_Api.Model;

namespace MVC_Cake_Api.Data
{
	public class DB : DbContext
	{
		public DB() 
		{ 
		
		}

		public DB(DbContextOptions<DB> options) : base(options)
		{

		}
		
		public DbSet<Cake_Api> All_Cakes { get; set; }
	}
}
