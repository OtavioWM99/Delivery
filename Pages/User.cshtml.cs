
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace DeliveryApp.Pages;

public class UserModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public UserModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public User User { get; set; }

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

        var response = await httpClient.GetAsync($"https://apifakedelivery.vercel.app/users/{id}");

        if (!response.IsSuccessStatusCode)
        {
            return NotFound();
        }

        var jsonString = await response.Content.ReadAsStringAsync();
        User = JsonSerializer.Deserialize<User>(jsonString, options);

        return Page();
    }
}
