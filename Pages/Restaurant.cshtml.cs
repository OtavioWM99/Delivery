
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DeliveryApp.Pages;

public class RestaurantModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public RestaurantModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public Restaurant Restaurant { get; set; }
    public IList<Food> Menu { get; set; }

    public async Task<IActionResult> OnGetAsync(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return NotFound();
        }

        var httpClient = _httpClientFactory.CreateClient();
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        // Fetch restaurant details
        var restaurantResponse = await httpClient.GetAsync($"https://apifakedelivery.vercel.app/restaurants/{id}");
        if (!restaurantResponse.IsSuccessStatusCode)
        {
            return NotFound();
        }
        var restaurantJson = await restaurantResponse.Content.ReadAsStringAsync();
        Restaurant = JsonSerializer.Deserialize<Restaurant>(restaurantJson, options);

        // Fetch all foods and filter by restaurantId
        var foodsResponse = await httpClient.GetStringAsync("https://apifakedelivery.vercel.app/foods");
        var allFoods = JsonSerializer.Deserialize<IList<Food>>(foodsResponse, options);
        Menu = allFoods.Where(f => f.RestaurantId == id).ToList();

        return Page();
    }
}
