using System.ComponentModel.DataAnnotations;

namespace MVC_Cake_Api.Model
{
	public class Cake_Api
	{
		[Key]

		public int Cake_Id { get; set; }

		public string Cake_Name { get; set; }

		public string Cake_Flavor { get; set; }

		public int Cake_Quantity { get; set; }

		public decimal Cake_Price { get; set; }

	}
}
