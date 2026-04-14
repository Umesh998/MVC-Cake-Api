using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Cake_Api.Data;
using MVC_Cake_Api.Model;

namespace MVC_Cake_Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CakesAPIController : ControllerBase
	{
		// DB context instance (Dependency Injection)
		private readonly DB dB;

		// Constructor - DB context injected by ASP.NET Core
		public CakesAPIController(DB dB)
		{
			this.dB = dB;
		}

		// =========================================================
		// GET: api/cake_api
		// Fetch all cakes from database
		// =========================================================
		[HttpGet]
		public async Task<IActionResult> Index()
		{
			// Fetch all records from All_Cakes table
			IEnumerable<Cake_Api> xData = await dB.All_Cakes.ToListAsync();

			// Return 200 OK with data
			return Ok(xData);
		}

		// =========================================================
		// POST: api/cake_api
		// Create a new cake record
		// =========================================================
		[HttpPost]
		public async Task<IActionResult> Create([FromBody] Cake_Api xData)
		{
			// Check if request body is null
			if (xData == null)
			{
				return BadRequest("Invalid Data");
			}

			// Validate model (based on DataAnnotations)
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			// Add new record to DB
			dB.All_Cakes.Add(xData);

			// Save changes asynchronously
			await dB.SaveChangesAsync();

			// Return created object
			return Ok(xData);
		}

		// =========================================================
		// PUT: api/cake_api
		// Update an existing cake
		// =========================================================
		[HttpPut]
		public async Task<IActionResult> Edit([FromBody] Cake_Api obj)
		{
			try
			{
				// Update existing record
				dB.All_Cakes.Update(obj);

				// Save changes
				await dB.SaveChangesAsync();

				return Ok(obj);
			}
			catch (Exception)
			{
				// Re-throw exception (not ideal for production)
				throw;
			}
		}

		// =========================================================
		// DELETE: api/cake_api/{id}
		// Delete a cake by ID
		// =========================================================
		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			// Find cake by primary key
			var cake = await dB.All_Cakes.FindAsync(id);

			// If not found, return 404
			if (cake == null)
			{
				return NotFound("Record not found");
			}

			// Remove record
			dB.All_Cakes.Remove(cake);

			// Save changes
			await dB.SaveChangesAsync();

			return Ok("Record deleted successfully");
		}

		// =========================================================
		// GET: api/cake_api/{id}
		// Get single cake by ID
		// =========================================================
		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			// Find cake by ID
			var cake = await dB.All_Cakes.FindAsync(id);

			// If not found, return 404
			if (cake == null)
			{
				return NotFound("Record not found");
			}

			return Ok(cake);
		}
	}
}

//using API_Cake_Inventory_System.Data;
//using API_Cake_Inventory_System.Model;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace API_Cake_Inventory_System.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class Cake_ApiController : ControllerBase
//    {
//        private readonly DB dB;
//        public Cake_ApiController(DB dB)
//        {
//            this.dB = dB;
//        }

//        [HttpGet]
//        public async Task<IActionResult> Index()
//        {
//            IEnumerable<Cake_Api> xData = await dB.All_Cakes.ToListAsync();
//            return Ok(xData);
//        }
//        [HttpPost]
//        public async Task<IActionResult> Create([FromBody] Cake_Api xData)
//        {
//            if (xData == null)
//            {
//                return BadRequest("Invalid Data");
//            }
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }
//            dB.All_Cakes.Add(xData);
//            await dB.SaveChangesAsync();
//            return Ok(xData);
//        }

//        [HttpPut]
//        public async Task<IActionResult> Edit([FromBody] Cake_Api obj)
//        {
//            try
//            {
//                dB.All_Cakes.Update(obj);
//                await dB.SaveChangesAsync();
//                return Ok(obj);
//            }
//            catch (Exception)
//            {
//                throw;
//            }
//        }
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var cake = await dB.All_Cakes.FindAsync(id);

//            if (cake == null)
//            {
//                return NotFound("Record not found");
//            }
//            dB.All_Cakes.Remove(cake);
//            await dB.SaveChangesAsync();
//            return Ok("Record deleted successfully");
//        }

//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetById(int id)
//        {
//            var cake = await dB.All_Cakes.FindAsync(id);
//            if (cake == null)
//            {
//                return NotFound("Record not found");
//            }
//            return Ok(cake);
//        }

