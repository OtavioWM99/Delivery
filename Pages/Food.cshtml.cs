
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace DeliveryApp.Pages;

public class FoodModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public FoodModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public Food Food { get; set; }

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

        var response = await httpClient.GetAsync($"https://apifakedelivery.vercel.app/foods/{id}");

        if (!response.IsSuccessStatusCode)
        {
            return NotFound();
        }

        var jsonString = await response.Content.ReadAsStringAsync();
        Food = JsonSerializer.Deserialize<Food>(jsonString, options);

        return Page();
    }
}
