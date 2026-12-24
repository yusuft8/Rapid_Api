
using AkademiQRapidApi.Models; // Modelinizin bulunduğu namespace'i eklemeyi unutmayın
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;

namespace AkademiQRapidApi.Controllers
{
    public class DailyMusicController(IConfiguration configuration) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://spotify81.p.rapidapi.com/top_200_tracks?country=TR&period=daily"),
                Headers =
                {
                    // Anahtar koda yazılmaz: dotnet user-secrets veya RapidApi__Key ortam değişkeninden okunur
                    { "x-rapidapi-key", configuration["RapidApi:Key"] },
                    { "x-rapidapi-host", "spotify81.p.rapidapi.com" },
                },
            };

            using (var response = await client.SendAsync(request))
            {
                if (response.IsSuccessStatusCode)
                {
                    var jsonBody = await response.Content.ReadAsStringAsync();
                    // Tüm listeyi deserialize ediyoruz
                    var values = JsonSerializer.Deserialize<List<DailyMusicModel.Class1>>(jsonBody);
                    // View'a tüm listeyi gönderiyoruz
                    return View(values);
                }
            }
            return View();
 
        }
    }
}