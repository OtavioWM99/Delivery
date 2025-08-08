
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DeliveryApp.Pages;

public class Restaurant
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; }

    [JsonPropertyName("image")]
    public string Image { get; set; }
}

public class Food
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; }

    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("image")]
    public string Image { get; set; }

    [JsonPropertyName("rating")]
    public double Rating { get; set; }

    [JsonPropertyName("restaurantId")]
    public string RestaurantId { get; set; }
}


public class IndexModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public IndexModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public IList<Restaurant> Restaurants { get; set; }
    public IList<Food> RecommendedFoods { get; set; }
    public Food Marmita { get; set; }
    public Restaurant XisDoVini { get; set; }


    public async Task OnGetAsync()
    {
        var httpClient = _httpClientFactory.CreateClient();
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        // Fetch all data in parallel
        var restaurantsTask = httpClient.GetStringAsync("https://apifakedelivery.vercel.app/restaurants");
        var foodsTask = httpClient.GetStringAsync("https://apifakedelivery.vercel.app/foods");
        var marmitaTask = httpClient.GetStringAsync("https://apifakedelivery.vercel.app/foods/1");
        var xisDoViniTask = httpClient.GetStringAsync("https://apifakedelivery.vercel.app/restaurants/1");

        await Task.WhenAll(restaurantsTask, foodsTask, marmitaTask, xisDoViniTask);

        Restaurants = JsonSerializer.Deserialize<IList<Restaurant>>(await restaurantsTask, options);
        RecommendedFoods = JsonSerializer.Deserialize<IList<Food>>(await foodsTask, options);
        Marmita = JsonSerializer.Deserialize<Food>(await marmitaTask, options);
        XisDoVini = JsonSerializer.Deserialize<Restaurant>(await xisDoViniTask, options);
    }
}
