
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DeliveryApp.Pages;

public class User
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("email")]
    public string Email { get; set; }

    [JsonPropertyName("saldo")]
    public string Saldo { get; set; }
}

public class UsersModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public UsersModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public IList<User> Users { get; set; }

    public async Task OnGetAsync()
    {
        var httpClient = _httpClientFactory.CreateClient();
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var response = await httpClient.GetStringAsync("https://apifakedelivery.vercel.app/users");
        Users = JsonSerializer.Deserialize<IList<User>>(response, options);
    }
}
