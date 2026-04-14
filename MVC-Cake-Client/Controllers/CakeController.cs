using Microsoft.AspNetCore.Mvc;
using MVC_Cake_Client.Models;

namespace MVC_Cake_Client.Controllers
{
	public class CakeController : Controller
	{
		private readonly HttpClient _httpClient;
		private readonly string _apiUrl;

		public CakeController(HttpClient httpClient, IConfiguration config)
		{
			_httpClient = httpClient;

			_apiUrl = config["ApiBaseUrl"] + "/api/CakesAPI";
		}

		//Get: /Cakes
		public async Task<IActionResult> Index()
		{
			List<Cake_Api> cakes = await _httpClient.GetFromJsonAsync<List<Cake_Api	>>(_apiUrl);
			return View(cakes);
		}

		//Get: /Cakes/Create
		public IActionResult Create()
		{
			return View();
		}

		//Post: /Cakes/Create
		[HttpPost]
		public async Task<IActionResult> Create(Cake_Api cake)
		{
			if (!ModelState.IsValid)
			{
				return View(cake);
			}

			await _httpClient.PostAsJsonAsync(_apiUrl, cake);
			return RedirectToAction(nameof(Index));
		}

		//GET: /Cakes/Edit/{id}

		public async Task<IActionResult> Edit(int id)
		{
			Cake_Api cake = await _httpClient.GetFromJsonAsync<Cake_Api>($"{_apiUrl}/{id}");
			if (cake == null)
			{
				return NotFound();
			}
			return View(cake);
		}

		//POST: /Cakes/Edit/{id}
		[HttpPost]
		public async Task<IActionResult> Edit(Cake_Api cake)
		{
			if (!ModelState.IsValid)
			{
				return View(cake);
			}
			await _httpClient.PutAsJsonAsync(_apiUrl, cake);
			return RedirectToAction(nameof(Index));
		}

		//GET: /Cakes/Delete/{id}
		public async Task<IActionResult> Delete(int id)
		{
			Cake_Api cake = await _httpClient.GetFromJsonAsync<Cake_Api>($"{_apiUrl}/{id}");
			if (cake == null)
			{
				return NotFound();
			}
			return View(cake);
		}

		//POST: /Cakes/Delete/{id}
		[HttpPost]
		[ValidateAntiForgeryToken]

		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			await _httpClient.DeleteAsync($"{_apiUrl}/{id}");
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Details(int id)
		{
			Cake_Api cake = await _httpClient.GetFromJsonAsync<Cake_Api>($"{_apiUrl}/{id}");
			if (cake == null)
			{
				return NotFound();
			}
			return View(cake);
		}

	}
}
